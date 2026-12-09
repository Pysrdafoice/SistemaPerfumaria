using System.ComponentModel.DataAnnotations;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.DTOs;

public record ItemVendaDto(
    int ProdutoId,
    string ProdutoNome,
    int Quantidade,
    decimal PrecoUnitario,
    decimal Subtotal);

public record VendaDto(
    int Id,
    DateTime CriadoEm,
    int? ClienteId,
    string? ClienteNome,
    TipoVenda Tipo,
    SituacaoVenda Situacao,
    decimal ValorTotal,
    decimal ValorRecebido,
    decimal ValorEmAberto,
    DateTime? CanceladaEm,
    string? MotivoCancelamento,
    IReadOnlyList<ItemVendaDto> Itens,
    IReadOnlyList<ParcelaDto> Parcelas);

public record VendaResumoDto(
    int Id,
    DateTime CriadoEm,
    int? ClienteId,
    string? ClienteNome,
    TipoVenda Tipo,
    SituacaoVenda Situacao,
    decimal ValorTotal,
    decimal ValorRecebido,
    decimal ValorEmAberto);

public class ItemVendaCriarDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe o produto.")]
    public int ProdutoId { get; set; }

    [Range(1, 100000, ErrorMessage = "A quantidade deve ser maior que zero.")]
    public int Quantidade { get; set; }
}

/// <summary>
/// Não há campo de preço nem de desconto: o preço vem do cadastro do produto no momento da venda.
/// </summary>
public class VendaCriarDto
{
    // GUID gerado pelo cliente (Angular) para cada venda. Se for repetido, a venda já registrada é devolvida.
    public Guid ChaveIdempotencia { get; set; }

    // Opcional na venda à vista; obrigatório no fiado.
    [Range(1, int.MaxValue, ErrorMessage = "Cliente inválido.")]
    public int? ClienteId { get; set; }

    [EnumDataType(typeof(TipoVenda), ErrorMessage = "Tipo de venda inválido.")]
    public TipoVenda Tipo { get; set; }

    // Obrigatória na venda à vista.
    [EnumDataType(typeof(FormaPagamento), ErrorMessage = "Forma de pagamento inválida.")]
    public FormaPagamento? FormaPagamento { get; set; }

    // Obrigatórios no fiado.
    [Range(1, 12, ErrorMessage = "A quantidade de parcelas deve estar entre 1 e 12.")]
    public int? QuantidadeParcelas { get; set; }

    public DateOnly? DataPrimeiroVencimento { get; set; }

    [Required(ErrorMessage = "Informe os itens da venda.")]
    [MinLength(1, ErrorMessage = "A venda deve ter pelo menos um item.")]
    [MaxLength(100, ErrorMessage = "A venda pode ter no máximo 100 itens.")]
    public List<ItemVendaCriarDto> Itens { get; set; } = new();
}

public class VendaCancelarDto
{
    [Required(ErrorMessage = "Informe o motivo do cancelamento.")]
    [MaxLength(300, ErrorMessage = "O motivo pode ter no máximo 300 caracteres.")]
    public string Motivo { get; set; } = string.Empty;
}
