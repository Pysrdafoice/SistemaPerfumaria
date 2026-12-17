using System.ComponentModel.DataAnnotations;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.DTOs;

public record MovimentacaoEstoqueDto(
    int Id,
    int ProdutoId,
    string ProdutoNome,
    TipoMovimentacaoEstoque Tipo,
    int Quantidade,
    int QuantidadeAnterior,
    int QuantidadePosterior,
    string? Observacao,
    int UsuarioId,
    string UsuarioNome,
    DateTime CriadoEm,
    int? VendaId);

/// <summary>Usado na entrada e na saída de estoque.</summary>
public class MovimentarEstoqueDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe o produto.")]
    public int ProdutoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
    public int Quantidade { get; set; }

    [MaxLength(300, ErrorMessage = "A observação pode ter no máximo 300 caracteres.")]
    public string? Observacao { get; set; }
}

public class AjusteEstoqueDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe o produto.")]
    public int ProdutoId { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "A quantidade contada não pode ser negativa.")]
    public int QuantidadeContada { get; set; }

    [Required(ErrorMessage = "Informe o motivo do ajuste.")]
    [MaxLength(300, ErrorMessage = "A observação pode ter no máximo 300 caracteres.")]
    public string Observacao { get; set; } = string.Empty;
}

public record AlertaEstoqueDto(
    int ProdutoId,
    string ProdutoNome,
    string? MarcaNome,
    string? CategoriaNome,
    int QuantidadeEstoque,
    int EstoqueMinimo,
    int QuantidadeDesejadaEstoque,
    int QuantidadeSugeridaReposicao);
