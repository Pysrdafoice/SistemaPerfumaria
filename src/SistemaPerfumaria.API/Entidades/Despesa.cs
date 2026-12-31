namespace SistemaPerfumaria.API.Entidades;

/// <summary>Gasto da loja. A descrição é livre: as categorias de despesa ainda não foram definidas.</summary>
public class Despesa : EntidadeDeUsuarioBase
{
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }

    // Dia em que o gasto foi pago, pela data local da loja.
    public DateOnly DataDespesa { get; set; }

    public string? Observacao { get; set; }
}
