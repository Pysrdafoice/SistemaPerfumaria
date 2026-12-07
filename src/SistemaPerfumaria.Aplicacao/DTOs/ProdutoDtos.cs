using System.ComponentModel.DataAnnotations;

namespace SistemaPerfumaria.Aplicacao.DTOs;

public record ProdutoDto(
    int Id,
    string Nome,
    string? Descricao,
    string? CodigoInterno,
    int MarcaId,
    string MarcaNome,
    decimal PrecoCusto,
    decimal PrecoVenda,
    int QuantidadeEstoque,
    int EstoqueMinimo,
    bool Ativo);

public class ProdutoSalvarDto
{
    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    [MaxLength(150, ErrorMessage = "O nome pode ter no máximo 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "A descrição pode ter no máximo 500 caracteres.")]
    public string? Descricao { get; set; }

    [MaxLength(50, ErrorMessage = "O código interno pode ter no máximo 50 caracteres.")]
    public string? CodigoInterno { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe a marca do produto.")]
    public int MarcaId { get; set; }

    [Range(0, 99999999.99, ErrorMessage = "O preço de custo deve ser maior ou igual a zero.")]
    public decimal PrecoCusto { get; set; }

    [Range(0, 99999999.99, ErrorMessage = "O preço de venda deve ser maior ou igual a zero.")]
    public decimal PrecoVenda { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "A quantidade em estoque não pode ser negativa.")]
    public int QuantidadeEstoque { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "O estoque mínimo não pode ser negativo.")]
    public int EstoqueMinimo { get; set; }

    public bool Ativo { get; set; } = true;
}
