

namespace SistemaPerfumaria.API.Entidades;

public class ItemVenda : EntidadeDeUsuarioBase
{
    public int VendaId { get; set; }
    public Venda Venda { get; set; } = null!;

    public int ProdutoId { get; set; }
    public Produto Produto { get; set; } = null!;

    public int Quantidade { get; set; }

    // Preços no momento da venda. Mudanças futuras no cadastro do produto não alteram vendas antigas.
    public decimal PrecoUnitario { get; set; }
    public decimal CustoUnitario { get; set; }

    public decimal Subtotal => Quantidade * PrecoUnitario;
}
