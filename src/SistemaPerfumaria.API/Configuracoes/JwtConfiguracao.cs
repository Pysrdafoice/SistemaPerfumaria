using System.Text;

namespace SistemaPerfumaria.API.Configuracoes;

public sealed class JwtConfiguracao
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiracaoMinutos { get; set; } = 60;

    public void Validar()
    {
        if (string.IsNullOrWhiteSpace(Key) || Encoding.UTF8.GetByteCount(Key) < 32)
            throw new InvalidOperationException("Jwt:Key deve conter pelo menos 32 bytes.");

        if (string.IsNullOrWhiteSpace(Issuer))
            throw new InvalidOperationException("Jwt:Issuer não foi configurado.");

        if (string.IsNullOrWhiteSpace(Audience))
            throw new InvalidOperationException("Jwt:Audience não foi configurado.");

        if (ExpiracaoMinutos <= 0)
            throw new InvalidOperationException("Jwt:ExpiracaoMinutos deve ser maior que zero.");
    }
}
