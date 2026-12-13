using System.ComponentModel.DataAnnotations;

namespace SistemaPerfumaria.API.DTOs;

public class CadastroUsuarioDto
{
    [Required(ErrorMessage = "Informe o nome.")]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha.")]
    [MinLength(10, ErrorMessage = "A senha deve ter pelo menos 10 caracteres.")]
    [MaxLength(200)]
    public string Senha { get; set; } = string.Empty;
}

public class LoginDto
{
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha.")]
    [MaxLength(200)]
    public string Senha { get; set; } = string.Empty;
}

public record LoginRespostaDto(string Token, DateTime ExpiraEmUtc, string Nome);

public record TokenGerado(string Token, DateTime ExpiraEmUtc);
