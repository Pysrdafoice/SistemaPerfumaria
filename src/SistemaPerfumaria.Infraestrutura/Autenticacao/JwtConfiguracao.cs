using System.Text;

namespace SistemaPerfumaria.Infraestrutura.Autenticacao;

public class JwtConfiguracao
{
    public const string Secao = "Jwt";

    public string Chave { get; set; } = string.Empty;
    public string Emissor { get; set; } = string.Empty;
    public string Publico { get; set; } = string.Empty;
    public int ExpiracaoMinutos { get; set; } = 60;

    public void Validar()
    {
        if (string.IsNullOrWhiteSpace(Chave) || Encoding.UTF8.GetByteCount(Chave) < 32)
            throw new InvalidOperationException(
                "A chave JWT (Jwt:Chave) não foi configurada ou tem menos de 32 caracteres. " +
                "Configure-a no user-secrets (desenvolvimento) ou em variável de ambiente (produção).");

        if (string.IsNullOrWhiteSpace(Emissor))
            throw new InvalidOperationException("Jwt:Emissor não foi configurado.");

        if (string.IsNullOrWhiteSpace(Publico))
            throw new InvalidOperationException("Jwt:Publico não foi configurado.");

        if (ExpiracaoMinutos <= 0)
            throw new InvalidOperationException("Jwt:ExpiracaoMinutos deve ser maior que zero.");
    }
}
