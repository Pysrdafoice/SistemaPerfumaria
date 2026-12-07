using System.ComponentModel.DataAnnotations;

namespace SistemaPerfumaria.Aplicacao.DTOs;

public record MarcaDto(int Id, string Nome, bool Ativa);

public class MarcaSalvarDto
{
    [Required(ErrorMessage = "O nome da marca é obrigatório.")]
    [MaxLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    public bool Ativa { get; set; } = true;
}
