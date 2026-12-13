using System.ComponentModel.DataAnnotations;

namespace SistemaPerfumaria.API.DTOs;

public record ConfiguracaoNegocioDto(
    int Id,
    string NomeEstabelecimento,
    string? NomeResponsavel,
    string? Telefone,
    string? Email,
    string? Endereco);

public class ConfiguracaoNegocioAtualizarDto
{
    [Required(ErrorMessage = "O nome do estabelecimento é obrigatório.")]
    [StringLength(150, ErrorMessage = "O nome do estabelecimento deve ter no máximo 150 caracteres.")]
    public string NomeEstabelecimento { get; set; } = string.Empty;

    [StringLength(150)]
    public string? NomeResponsavel { get; set; }

    [StringLength(20)]
    public string? Telefone { get; set; }

    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(150)]
    public string? Email { get; set; }

    [StringLength(250)]
    public string? Endereco { get; set; }
}
