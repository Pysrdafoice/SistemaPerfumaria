namespace SistemaPerfumaria.API.Entidades;

/// <summary>
/// Pedido de "esqueci minha senha". Guarda só o resumo (hash) do código de 6 dígitos enviado por e-mail,
/// nunca o código em si. Cada pedido vale uma vez só e por pouco tempo.
/// </summary>
public class RecuperacaoSenha : EntidadeBase
{
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    /// <summary>Resumo do código (HMAC-SHA256 em hexadecimal).</summary>
    public string CodigoHash { get; set; } = string.Empty;

    public DateTime ExpiraEmUtc { get; set; }

    /// <summary>Quando o código foi usado ou invalidado (UTC). Nulo enquanto ainda vale.</summary>
    public DateTime? UsadoEm { get; set; }

    /// <summary>Quantas vezes alguém errou o código deste pedido.</summary>
    public int Tentativas { get; set; }
}
