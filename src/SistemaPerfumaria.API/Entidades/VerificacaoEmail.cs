namespace SistemaPerfumaria.API.Entidades;

/// <summary>
/// Pedido de confirmação do e-mail de uma conta nova. Guarda só o resumo (hash) do token enviado no link,
/// nunca o token em si. Cada conta tem no máximo um pedido pendente, garantido por índice único.
/// </summary>
public class VerificacaoEmail : EntidadeBase
{
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    /// <summary>Resumo do token (SHA-256 em hexadecimal). O token tem 256 bits aleatórios.</summary>
    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiraEmUtc { get; set; }

    /// <summary>Quando o link confirmou o e-mail (UTC).</summary>
    public DateTime? UsadoEm { get; set; }

    /// <summary>Quando o link deixou de valer porque outro foi pedido (UTC).</summary>
    public DateTime? InvalidadoEm { get; set; }
}
