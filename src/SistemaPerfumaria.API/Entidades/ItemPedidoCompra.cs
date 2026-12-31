namespace SistemaPerfumaria.API.Entidades;

public class ItemPedidoCompra : EntidadeDeUsuarioBase
{
    public int PedidoCompraId { get; set; }
    public PedidoCompra PedidoCompra { get; set; } = null!;

    public int ProdutoId { get; set; }
    public Produto Produto { get; set; } = null!;

    public int Quantidade { get; set; }

    /// <summary>Preço de revista de cada unidade.</summary>
    public decimal PrecoRevista { get; set; }

    /// <summary>O que a revendedora paga por unidade: preço de revista menos o desconto.</summary>
    public decimal CustoUnitario { get; set; }

    public decimal Subtotal => CustoUnitario * Quantidade;
}
