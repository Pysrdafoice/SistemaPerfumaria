using System.ComponentModel.DataAnnotations;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.DTOs;

public record ItemPedidoCompraDto(
    int ProdutoId,
    string ProdutoNome,
    int Quantidade,
    decimal PrecoRevista,
    decimal CustoUnitario,
    decimal Subtotal);

public record PedidoCompraDto(
    int Id,
    int MarcaId,
    string MarcaNome,
    DateOnly DataFaturamento,
    ModalidadePagamentoCompra Modalidade,
    decimal PercentualDesconto,
    int? Pontos,
    int? PedidoMinimoPontos,
    bool AbaixoDoPedidoMinimo,
    DateOnly DataVencimento,
    SituacaoPedidoCompra Situacao,
    bool EmAtraso,
    DateOnly? DataPagamento,
    decimal ValorProdutos,
    decimal ValorMulta,
    decimal ValorJuros,
    decimal ValorTotal,
    string? Observacao,
    IReadOnlyList<ItemPedidoCompraDto> Itens,
    DateTime CriadoEm);

public class ItemPedidoCompraCriarDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe o produto.")]
    public int ProdutoId { get; set; }

    [Range(1, 100000, ErrorMessage = "A quantidade deve estar entre 1 e 100.000.")]
    public int Quantidade { get; set; }

    [Range(0.01, 99999999.99, ErrorMessage = "O preço de revista deve ser maior que zero.")]
    public decimal PrecoRevista { get; set; }
}

public class PedidoCompraCriarDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe a marca.")]
    public int MarcaId { get; set; }

    // Se não for informada, vale a data de hoje. Não pode ser futura.
    public DateOnly? DataFaturamento { get; set; }

    [EnumDataType(typeof(ModalidadePagamentoCompra), ErrorMessage = "Modalidade de pagamento inválida.")]
    public ModalidadePagamentoCompra Modalidade { get; set; } = ModalidadePagamentoCompra.PosPago;

    // Pós-pago: se não for informado, vale o faturamento mais o prazo da marca.
    public DateOnly? DataVencimento { get; set; }

    // Se não for informado, vale o desconto da marca.
    [Range(0, 100, ErrorMessage = "O desconto deve estar entre 0 e 100%.")]
    public decimal? PercentualDesconto { get; set; }

    [Range(0, 100000, ErrorMessage = "Os pontos devem estar entre 0 e 100.000.")]
    public int? Pontos { get; set; }

    [MaxLength(300, ErrorMessage = "A observação pode ter no máximo 300 caracteres.")]
    public string? Observacao { get; set; }

    [Required(ErrorMessage = "Informe ao menos um produto.")]
    [MinLength(1, ErrorMessage = "Informe ao menos um produto.")]
    [MaxLength(200, ErrorMessage = "O pedido pode ter no máximo 200 produtos.")]
    public List<ItemPedidoCompraCriarDto> Itens { get; set; } = new();
}

public class PagarPedidoCompraDto
{
    // Se não for informada, vale a data de hoje. Não pode ser futura.
    public DateOnly? DataPagamento { get; set; }

    [Range(0, 99999999.99, ErrorMessage = "A multa não pode ser negativa.")]
    public decimal ValorMulta { get; set; }

    [Range(0, 99999999.99, ErrorMessage = "Os juros não podem ser negativos.")]
    public decimal ValorJuros { get; set; }
}
