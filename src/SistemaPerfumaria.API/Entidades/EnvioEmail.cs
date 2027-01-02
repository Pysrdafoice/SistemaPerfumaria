using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Entidades;

/// <summary>Histórico e controle dos e-mails automáticos: um registro por usuário, tipo e dia.</summary>
public class EnvioEmail : EntidadeDeUsuarioBase
{
    public TipoEmail Tipo { get; set; }

    /// <summary>Dia do resumo no horário da loja.</summary>
    public DateOnly DataReferencia { get; set; }
    public StatusEnvioEmail Status { get; set; }
    public int Tentativas { get; set; }
    public DateTime UltimaTentativaEm { get; set; }
    public DateTime? ProximaTentativaEm { get; set; }

    /// <summary>Quando o provedor aceitou.</summary>
    public DateTime? EnviadoEm { get; set; }

    /// <summary>Quando o provedor confirmou a entrega.</summary>
    public DateTime? EntregueEm { get; set; }

    /// <summary>messageId devolvido pelo Brevo, para localizar o envio no painel deles.</summary>
    public string? IdentificadorProvedor { get; set; }
    public string? Erro { get; set; }
}
