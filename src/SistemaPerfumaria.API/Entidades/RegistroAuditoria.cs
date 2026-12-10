using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Entidades;

/// <summary>
/// Registro de operações importantes: quem fez, o quê e quando. Só é gravado, nunca alterado.
/// A descrição não deve conter senhas, tokens nem dados pessoais desnecessários.
/// </summary>
public class RegistroAuditoria : EntidadeBase
{
    public int? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public AcaoAuditoria Acao { get; set; }
    public string Entidade { get; set; } = string.Empty;
    public int? EntidadeId { get; set; }
    public string Descricao { get; set; } = string.Empty;
}
