using System.ComponentModel.DataAnnotations;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.DTOs;

public record ProdutoDto(
    int Id,
    string Nome,
    string? Descricao,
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
    bool Ativo,
    DateTime DataCadastro,
    long? ImagemVersao);

/// <summary>
/// Não recebe QuantidadeEstoque: o estoque só muda por movimentação (etapa 2).
/// O estoque mínimo também não é informado: é fixo e automático (Produto.EstoqueMinimo).
/// </summary>
public class ProdutoSalvarDto
{
    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    [MaxLength(150, ErrorMessage = "O nome pode ter no máximo 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "A descrição pode ter no máximo 500 caracteres.")]
    public string? Descricao { get; set; }

    [MaxLength(5, ErrorMessage = "O código de catálogo pode ter no máximo 5 caracteres.")]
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

    [Range(0, int.MaxValue, ErrorMessage = "A quantidade desejada não pode ser negativa.")]
    public int QuantidadeDesejadaEstoque { get; set; }

    public bool Ativo { get; set; } = true;
}

/// <summary>
/// Cadastro de produto novo. A quantidade inicial, se informada, vira a primeira entrada de estoque.
/// </summary>
public class ProdutoCriarDto : ProdutoSalvarDto
{
    [Range(0, 1000000, ErrorMessage = "A quantidade inicial deve estar entre 0 e 1.000.000.")]
    public int QuantidadeInicial { get; set; }
}
