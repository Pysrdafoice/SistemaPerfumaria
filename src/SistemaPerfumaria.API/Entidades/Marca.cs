
namespace SistemaPerfumaria.API.Entidades;

public class Marca : EntidadeDeUsuarioBase
{
    public string Nome { get; set; } = string.Empty;
    public bool Ativa { get; set; } = true;

    /// <summary>Quando a foto foi enviada pela última vez. Nulo: a marca não tem foto.</summary>
    public DateTime? ImagemAtualizadaEm { get; set; }

    // A marca também é a fornecedora: de quem a revendedora compra. Os três campos são opcionais.

    /// <summary>Desconto de revendedora sobre o preço de revista (ex.: 30). Define o custo de compra.</summary>
    public decimal? PercentualDesconto { get; set; }

    /// <summary>Dias entre o faturamento do pedido e o vencimento do boleto.</summary>
    public int? PrazoPagamentoDias { get; set; }

    /// <summary>Pedido mínimo em pontos exigido pela marca (ex.: Avon 25, Natura 50).</summary>
    public int? PedidoMinimoPontos { get; set; }

    public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}
