using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SistemaPerfumaria.API.BackgroundServices;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.Controllers;
using SistemaPerfumaria.API.DadosDeTeste;
using SistemaPerfumaria.API.Extensions;
using SistemaPerfumaria.API.Middlewares;

var builder = WebApplication.CreateBuilder(args);
Ambientes.Validar(builder.Environment);

var jwt = builder.Configuration.GetSection("Jwt").Get<JwtConfiguracao>()
    ?? throw new InvalidOperationException("A seção Jwt não foi configurada.");
jwt.Validar();
builder.Services.AddSingleton(jwt);
builder.Services.AddSingleton(
    builder.Configuration.GetSection("Autenticacao").Get<AutenticacaoConfiguracao>()
    ?? new AutenticacaoConfiguracao());

var email = builder.Configuration.GetSection("Email").Get<EmailConfiguracao>() ?? new EmailConfiguracao();
email.Validar(builder.Environment);
builder.Services.AddSingleton(email);
var homologacao = builder.Configuration.GetSection("Homologacao").Get<HomologacaoConfiguracao>()
    ?? new HomologacaoConfiguracao();
homologacao.Validar();
builder.Services.AddSingleton(homologacao);
builder.Services.AddSingleton(
    builder.Configuration.GetSection("Frontend").Get<FrontendConfiguracao>()
    ?? new FrontendConfiguracao());

builder.Services
    .AddControllers()
    .ConfigureApplicationPartManager(partes =>
    {
        if (!builder.Environment.PermiteFerramentasDeTeste())
            partes.FeatureProviders.Add(new SemHomologacao());
    })
    // Um tipo de dado errado no JSON não pode devolver nomes internos do código.
    .AddJsonOptions(opcoes => opcoes.AllowInputFormatterExceptionMessages = false);
builder.Services.AdicionarPersistencia(builder.Configuration);
builder.Services.AdicionarServicosDaAplicacao(builder.Environment);

builder.Services.AddOptions<NotificacaoOptions>()
    .BindConfiguration(NotificacaoOptions.Secao)
    .Validate(
        opcoes => opcoes.IntervaloValido,
        $"Notificacoes:IntervaloMinutos deve ficar entre 1 e {NotificacaoOptions.IntervaloMaximoMinutos}.")
    .Validate(
        opcoes => opcoes.FusoValido,
        "Notificacoes:FusoHorario não é um fuso conhecido. Use, por exemplo, America/Sao_Paulo.")
    .Validate(
        opcoes => opcoes.SegredoValido,
        $"Notificacoes:SegredoAgendador deve ter pelo menos {Segredo.TamanhoMinimo} caracteres.")
    .ValidateOnStart();
builder.Services.AddHostedService<NotificacaoBackgroundService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opcoes =>
    {
        opcoes.MapInboundClaims = false;
        opcoes.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
            NameClaimType = "name"
        };
        opcoes.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = contexto =>
            {
                var logger = contexto.HttpContext.RequestServices
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger("JwtBearer");
                logger.LogWarning(
                    "Falha na validação JWT. Tipo da exceção: {TipoExcecao}",
                    contexto.Exception.GetType().Name);
                return Task.CompletedTask;
            }
        };
    });
// Toda rota exige usuário autenticado, salvo as marcadas com [AllowAnonymous].
builder.Services.AddAuthorization(opcoes =>
    opcoes.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

builder.Services.AddRateLimiter(opcoes =>
{
    opcoes.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    opcoes.OnRejected = async (rejeicao, cancelamento) =>
        await rejeicao.HttpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status429TooManyRequests,
            Title = "Muitas tentativas",
            Detail = "Muitas tentativas em pouco tempo. Aguarde um minuto e tente de novo."
        }, cancelamento);

    opcoes.AddPolicy(PoliticasDeLimite.Autenticacao, contexto =>
        RateLimitPartition.GetFixedWindowLimiter(
            PoliticasDeLimite.IpDoVisitante(contexto),
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = PoliticasDeLimite.TentativasDeAcessoPorMinuto,
                Window = TimeSpan.FromMinutes(1)
            }));

    // Vale para todas as rotas: por conta quando há login, por IP quando não há.
    opcoes.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(contexto =>
    {
        var conta = contexto.User.FindFirst("sub")?.Value;
        return RateLimitPartition.GetFixedWindowLimiter(
            conta is null ? $"ip:{PoliticasDeLimite.IpDoVisitante(contexto)}" : $"conta:{conta}",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = conta is null
                    ? PoliticasDeLimite.RequisicoesSemLoginPorMinuto
                    : PoliticasDeLimite.RequisicoesPorContaPorMinuto,
                Window = TimeSpan.FromMinutes(1)
            });
    });
});

// Em produção a API roda atrás do proxy do Render, que termina o HTTPS.
builder.Services.Configure<ForwardedHeadersOptions>(opcoes =>
{
    opcoes.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    opcoes.KnownIPNetworks.Clear();
    opcoes.KnownProxies.Clear();
});

builder.Services.AddHsts(opcoes => opcoes.MaxAge = TimeSpan.FromDays(365));
builder.Services.AddHealthChecks()
    .AddCheck<BancoHealthCheck>("banco", timeout: TimeSpan.FromSeconds(5));

var origensPermitidas = builder.Configuration
    .GetSection("Cors:OrigensPermitidas")
    .Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(opcoes =>
{
    opcoes.AddPolicy("Frontend", politica =>
        politica
            .WithOrigins(origensPermitidas)
            .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
            .WithHeaders("Accept", "Authorization", "Content-Type"));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opcoes =>
{
    opcoes.IncludeXmlComments(typeof(Program).Assembly);

    opcoes.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Cole apenas o token JWT."
    });

    opcoes.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Depois do Build, para não atrapalhar o dotnet ef, que para aqui e pode receber outra conexão.
BancoDoAmbiente.Conferir(
    app.Environment,
    app.Configuration.GetConnectionString("ConexaoPadrao")!,
    app.Configuration[BancoDoAmbiente.ChaveAutorizacao]);

if (await DadosDeTesteComando.ExecutarAsync(app, args))
    return;

using (var escopo = app.Services.CreateScope())
{
    await UsuariosIniciaisSemeador.SemearAsync(escopo.ServiceProvider, app.Configuration);
}

app.UseForwardedHeaders();
app.Use((contexto, proximo) =>
{
    contexto.Response.Headers.XContentTypeOptions = "nosniff";
    contexto.Response.Headers.XFrameOptions = "DENY";
    return proximo(contexto);
});
app.UseMiddleware<TratamentoDeExcecoesMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("Frontend");
app.UseAuthentication();
// Antes da autorização, para contar também quem insiste sem login.
app.UseRateLimiter();
app.UseAuthorization();
// O Render reinicia a API quando /health falha. Uma queda do banco não pode causar isso, por isso fica separada.
app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => false })
    .AllowAnonymous()
    .DisableRateLimiting();
app.MapHealthChecks("/health/banco").AllowAnonymous();
app.MapControllers();

app.Run();
