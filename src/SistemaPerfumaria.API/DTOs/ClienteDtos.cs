using System.ComponentModel.DataAnnotations;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.DTOs;

public record ClienteDto(
    int Id,
    string Nome,
    string Telefone,
    string? Email,
    NivelCliente Nivel,
    bool Ativo,
    DateTime DataCadastro,
    string? Observacao,
    DateOnly? DataNascimento);

public class ClienteSalvarDto
{
    [Required(ErrorMessage = "O nome do cliente é obrigatório.")]
    [MaxLength(150, ErrorMessage = "O nome pode ter no máximo 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O telefone é obrigatório.")]
    [RegularExpression(@"^(?:\d{11}|\(\d{2}\) \d{5}-\d{4})$", ErrorMessage = "Informe um telefone com DDD e 11 dígitos.")]
    public string Telefone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Informe um e-mail válido ou deixe o campo em branco (null).")]
    [MaxLength(150, ErrorMessage = "O e-mail pode ter no máximo 150 caracteres.")]
    public string? Email { get; set; }

    [EnumDataType(typeof(NivelCliente), ErrorMessage = "Nível de cliente inválido.")]
    public NivelCliente Nivel { get; set; } = NivelCliente.Nivel1;

    public DateOnly? DataNascimento { get; set; }

    public bool Ativo { get; set; } = true;

    [MaxLength(500, ErrorMessage = "A observação pode ter no máximo 500 caracteres.")]
    public string? Observacao { get; set; }
}
