using System.ComponentModel.DataAnnotations;

namespace SistemaPerfumaria.Aplicacao.DTOs;

public record DespesaDto(
    int Id,
    string Descricao,
    decimal Valor,
    DateOnly DataDespesa,
    string? Observacao,
    int UsuarioId,
    DateTime CriadoEm);

public class DespesaSalvarDto
{
    [Required(ErrorMessage = "A descrição da despesa é obrigatória.")]
    [MaxLength(200, ErrorMessage = "A descrição pode ter no máximo 200 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    [Range(0.01, 99999999.99, ErrorMessage = "O valor da despesa deve ser maior que zero.")]
    public decimal Valor { get; set; }

    // Se não for informada, vale a data de hoje. Não pode ser futura.
    public DateOnly? DataDespesa { get; set; }

    [MaxLength(300, ErrorMessage = "A observação pode ter no máximo 300 caracteres.")]
    public string? Observacao { get; set; }
}
