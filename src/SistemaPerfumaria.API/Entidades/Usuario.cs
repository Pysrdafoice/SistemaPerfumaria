
namespace SistemaPerfumaria.API.Entidades;

public class Usuario : EntidadeBase
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;

    /// <summary>Quando o usuário aceitou a Política de Privacidade (UTC). Nulo para contas criadas antes do aceite existir.</summary>
    public DateTime? AceitouPoliticaEm { get; set; }

    /// <summary>Versão da Política de Privacidade aceita (ex.: 2026-12-23).</summary>
    public string? VersaoPoliticaAceita { get; set; }
}
