using System.ComponentModel.DataAnnotations;

namespace SistemaPerfumaria.Aplicacao.DTOs;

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
