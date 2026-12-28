using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.Extensions;
using SistemaPerfumaria.API.Middlewares;

var builder = WebApplication.CreateBuilder(args);

var jwt = builder.Configuration.GetSection("Jwt").Get<JwtConfiguracao>()
    ?? throw new InvalidOperationException("A seção Jwt não foi configurada.");
jwt.Validar();
builder.Services.AddSingleton(jwt);
builder.Services.AddSingleton(
    builder.Configuration.GetSection("Autenticacao").Get<AutenticacaoConfiguracao>()
    ?? new AutenticacaoConfiguracao());

builder.Services.AddSingleton(
    builder.Configuration.GetSection("Email").Get<EmailConfiguracao>()
    ?? new EmailConfiguracao());

builder.Services.AddControllers();
builder.Services.AdicionarPersistencia(builder.Configuration);
builder.Services.AdicionarServicosDaAplicacao();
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
    opcoes.AddPolicy(PoliticasDeLimite.Autenticacao, contexto =>
        RateLimitPartition.GetFixedWindowLimiter(
            contexto.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1)
            }));
});

// Em produção a API roda atrás do proxy do Render, que termina o HTTPS.
builder.Services.Configure<ForwardedHeadersOptions>(opcoes =>
{
    opcoes.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    opcoes.KnownIPNetworks.Clear();
    opcoes.KnownProxies.Clear();
});

builder.Services.AddHealthChecks();

var origensPermitidas = builder.Configuration
    .GetSection("Cors:OrigensPermitidas")
    .Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(opcoes =>
{
    opcoes.AddPolicy("Frontend", politica =>
        politica
            .WithOrigins(origensPermitidas)
            .WithMethods("GET", "POST", "PUT", "DELETE")
            .WithHeaders("Accept", "Authorization", "Content-Type"));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opcoes =>
{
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

using (var escopo = app.Services.CreateScope())
{
    await UsuariosIniciaisSemeador.SemearAsync(escopo.ServiceProvider, app.Configuration);
}

app.UseForwardedHeaders();
app.UseMiddleware<TratamentoDeExcecoesMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapHealthChecks("/health").AllowAnonymous();
app.MapControllers();

app.Run();
