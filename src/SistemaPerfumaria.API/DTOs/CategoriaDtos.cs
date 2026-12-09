using System.ComponentModel.DataAnnotations;

namespace SistemaPerfumaria.API.DTOs;

public record CategoriaDto(int Id, string Nome, bool Ativa);

public class CategoriaSalvarDto
{
    [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
    [MaxLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    public bool Ativa { get; set; } = true;
}
