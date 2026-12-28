using System.ComponentModel.DataAnnotations;

namespace SistemaPerfumaria.API.DTOs;

public record MarcaDto(
    int Id,
    string Nome,
    bool Ativa,
    decimal? PercentualDesconto,
    int? PrazoPagamentoDias,
    int? PedidoMinimoPontos,
    long? ImagemVersao);

public class MarcaSalvarDto
{
    [Required(ErrorMessage = "O nome da marca é obrigatório.")]
    [MaxLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    public bool Ativa { get; set; } = true;

    [Range(0, 100, ErrorMessage = "O desconto deve estar entre 0 e 100%.")]
    public decimal? PercentualDesconto { get; set; }

    [Range(0, 365, ErrorMessage = "O prazo de pagamento deve estar entre 0 e 365 dias.")]
    public int? PrazoPagamentoDias { get; set; }

    [Range(0, 100000, ErrorMessage = "O pedido mínimo deve estar entre 0 e 100.000 pontos.")]
    public int? PedidoMinimoPontos { get; set; }
}
