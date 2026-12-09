using System.ComponentModel.DataAnnotations;

namespace SistemaPerfumaria.API.DTOs;

public class MarcaDto
{
    public int Id { get; set; }
    [Required(ErrorMessage = "O nome da marca é obrigatório.")]
    [MaxLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    public bool Ativa { get; set; } = true;
}
