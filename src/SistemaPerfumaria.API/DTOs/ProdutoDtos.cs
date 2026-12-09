using System.ComponentModel.DataAnnotations;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.DTOs;

public record ProdutoDto(
    int Id,
    string Nome,
    string? Descricao,
    string? CodigoInterno,
    string? CodigoCatalogo,
    int? CategoriaId,
    string? CategoriaNome,
    int? MarcaId,
    string? MarcaNome,
    decimal? Medida,
    UnidadeMedida? Unidade,
    decimal PrecoCusto,
    decimal PrecoVenda,
    int QuantidadeEstoque,
    int EstoqueMinimo,
    int QuantidadeDesejadaEstoque,
    bool Ativo);

/// <summary>
/// Não recebe QuantidadeEstoque: o estoque só muda por movimentação (etapa 2).
/// O produto novo começa com estoque zero.
/// </summary>
public class ProdutoSalvarDto
{
    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    [MaxLength(150, ErrorMessage = "O nome pode ter no máximo 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "A descrição pode ter no máximo 500 caracteres.")]
    public string? Descricao { get; set; }

    [MaxLength(50, ErrorMessage = "O código interno pode ter no máximo 50 caracteres.")]
    public string? CodigoInterno { get; set; }

    [MaxLength(50, ErrorMessage = "O código de catálogo pode ter no máximo 50 caracteres.")]
    public string? CodigoCatalogo { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Categoria inválida.")]
    public int? CategoriaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Marca inválida.")]
    public int? MarcaId { get; set; }

    [Range(0.001, 9999999.999, ErrorMessage = "A medida deve ser maior que zero.")]
    public decimal? Medida { get; set; }

    [EnumDataType(typeof(UnidadeMedida), ErrorMessage = "Unidade de medida inválida.")]
    public UnidadeMedida? Unidade { get; set; }

    [Range(0, 99999999.99, ErrorMessage = "O preço de custo deve ser maior ou igual a zero.")]
    public decimal PrecoCusto { get; set; }

    [Range(0, 99999999.99, ErrorMessage = "O preço de venda deve ser maior ou igual a zero.")]
    public decimal PrecoVenda { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "O estoque mínimo não pode ser negativo.")]
    public int EstoqueMinimo { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "A quantidade desejada não pode ser negativa.")]
    public int QuantidadeDesejadaEstoque { get; set; }

    public bool Ativo { get; set; } = true;
}
