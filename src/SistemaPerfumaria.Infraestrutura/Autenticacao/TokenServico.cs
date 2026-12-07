using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SistemaPerfumaria.Aplicacao.DTOs;
using SistemaPerfumaria.Aplicacao.Interfaces;
using SistemaPerfumaria.Dominio.Entidades;

namespace SistemaPerfumaria.Infraestrutura.Autenticacao;

public class TokenServico : ITokenServico
{
    private readonly JwtConfiguracao _jwt;

    public TokenServico(JwtConfiguracao jwt)
    {
        _jwt = jwt;
    }

    public TokenGerado GerarToken(Usuario usuario)
    {
        var agora = DateTime.UtcNow;
        var expiraEm = agora.AddMinutes(_jwt.ExpiracaoMinutos);

        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Chave));

        var descritor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
                new Claim(JwtRegisteredClaimNames.Name, usuario.Nome),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            }),
            Issuer = _jwt.Emissor,
            Audience = _jwt.Publico,
            NotBefore = agora,
            Expires = expiraEm,
            SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descritor);

        return new TokenGerado(token, expiraEm);
    }
}
