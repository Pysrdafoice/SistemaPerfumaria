using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Entidades;

public class Cliente : EntidadeDeUsuarioBase
{
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string? Email { get; set; }

    /// <summary>Dia e mês servem para o filtro de aniversariantes. Opcional.</summary>
    public DateOnly? DataNascimento { get; set; }
    public NivelCliente Nivel { get; set; } = NivelCliente.Nivel1;
    public bool Ativo { get; set; } = true;
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
    public string? Observacao { get; set; }
}
