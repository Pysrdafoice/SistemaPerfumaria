using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Entidades;

/// <summary>
/// Pedido de compra feito à marca (que também é a fornecedora). Cada pedido é de uma marca só.
/// Ao ser criado, dá entrada no estoque; o dinheiro vira despesa quando o boleto é pago
/// (ou na hora, no pré-pago).
/// </summary>
public class PedidoCompra : EntidadeBase
{
    public int MarcaId { get; set; }
    public Marca Marca { get; set; } = null!;

    /// <summary>Dia do faturamento do pedido. O prazo do boleto conta a partir dele, não da entrega.</summary>
    public DateOnly DataFaturamento { get; set; }

    public ModalidadePagamentoCompra Modalidade { get; set; }

    /// <summary>Desconto de revendedora aplicado neste pedido (cópia do valor usado na hora).</summary>
    public decimal PercentualDesconto { get; set; }

    /// <summary>Pontos que o pedido somou, para conferir o pedido mínimo da marca.</summary>
    public int? Pontos { get; set; }

    public DateOnly DataVencimento { get; set; }
    public SituacaoPedidoCompra Situacao { get; set; } = SituacaoPedidoCompra.AguardandoPagamento;

    public DateOnly? DataPagamento { get; set; }
    public decimal ValorMulta { get; set; }
    public decimal ValorJuros { get; set; }

    public string? Observacao { get; set; }

    // Despesa criada quando o pedido foi pago.
    public int? DespesaId { get; set; }
    public Despesa? Despesa { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public ICollection<ItemPedidoCompra> Itens { get; set; } = new List<ItemPedidoCompra>();

    /// <summary>Valor dos produtos, já com o desconto: é o valor do boleto.</summary>
    public decimal ValorProdutos => Itens.Sum(i => i.Subtotal);

    /// <summary>Total pago (produtos, multa e juros) ou, enquanto não pago, o valor do boleto.</summary>
    public decimal ValorTotal => ValorProdutos + ValorMulta + ValorJuros;

    public bool EstaEmAtraso(DateOnly hoje) =>
        Situacao == SituacaoPedidoCompra.AguardandoPagamento && DataVencimento < hoje;
}
