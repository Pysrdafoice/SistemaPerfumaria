using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SistemaPerfumaria.Aplicacao.Interfaces;
using SistemaPerfumaria.Aplicacao.Servicos;
using SistemaPerfumaria.Infraestrutura.Autenticacao;
using SistemaPerfumaria.Infraestrutura.Persistencia;

namespace SistemaPerfumaria.API.Extensions;

public static class AutenticacaoExtensions
{
    public static IServiceCollection AdicionarAutenticacao(
        this IServiceCollection servicos, IConfiguration configuracao)
    {
        var jwt = configuracao.GetSection(JwtConfiguracao.Secao).Get<JwtConfiguracao>()
            ?? new JwtConfiguracao();
        jwt.Validar();

        servicos.AddSingleton(jwt);

        servicos
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opcoes =>
            {
                opcoes.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Emissor,

                    ValidateAudience = true,
                    ValidAudience = jwt.Publico,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Chave)),
                    ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        servicos.AddAuthorization();

        servicos.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
        servicos.AddScoped<IHashSenhaServico, HashSenhaServico>();
        servicos.AddScoped<ITokenServico, TokenServico>();
        servicos.AddScoped<IAutenticacaoServico, AutenticacaoServico>();

        return servicos;
    }
}
