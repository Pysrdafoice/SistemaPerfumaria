using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.Extensions;
using SistemaPerfumaria.API.Middlewares;
using SistemaPerfumaria.Infraestrutura.Dados;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("ConexaoPadrao")

    ?? throw new InvalidOperationException("A conexão 'ConexaoPadrao' não foi encontrada no secrets.json.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
builder.Services.AddControllers();
builder.Services.AdicionarPersistencia(builder.Configuration);
builder.Services.AdicionarServicosDaAplicacao();
builder.Services.AdicionarAutenticacao(builder.Configuration);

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

app.UseMiddleware<TratamentoDeExcecoesMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
