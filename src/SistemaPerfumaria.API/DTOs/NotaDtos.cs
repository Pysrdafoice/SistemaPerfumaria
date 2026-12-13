using System.ComponentModel.DataAnnotations;

namespace SistemaPerfumaria.API.DTOs;

public record NotaDto(
    int Id,
    string? Topico,
    string? Texto,
    int? ClienteId,
    string? NomeCliente,
    DateTime CriadoEm);

public class NotaCriarDto
{
    [MaxLength(100, ErrorMessage = "O tópico pode ter no máximo 100 caracteres.")]
    public string? Topico { get; set; }

    [MaxLength(2000, ErrorMessage = "O texto pode ter no máximo 2.000 caracteres.")]
    public string? Texto { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Cliente inválido.")]
    public int? ClienteId { get; set; }
}
