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

    /// <summary>Marcado quando a pessoa aceita a Política de Privacidade e o tratamento de dados (LGPD).</summary>
    public bool AceitouPolitica { get; set; }

    /// <summary>Versão da política exibida a quem aceitou.</summary>
    [MaxLength(20)]
    public string? VersaoPolitica { get; set; }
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

/// <param name="PoliticaPendente">
/// Verdadeiro quando o usuário ainda não aceitou a versão vigente da Política de Privacidade.
/// </param>
public record LoginRespostaDto(string Token, DateTime ExpiraEmUtc, string Nome, bool PoliticaPendente = false);

/// <summary>Resposta do cadastro. Não inicia sessão: falta confirmar o e-mail.</summary>
/// <param name="EmailEnviado">Falso quando o e-mail de confirmação não saiu e é preciso pedir o reenvio.</param>
public record CadastroRespostaDto(string Email, bool EmailEnviado);

public class ConfirmarEmailDto
{
    [Required(ErrorMessage = "O link de confirmação está incompleto.")]
    [MaxLength(100)]
    public string Token { get; set; } = string.Empty;
}

public class ReenviarConfirmacaoDto
{
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;
}

public class AceitePoliticaDto
{
    [Required(ErrorMessage = "Informe a versão da política.")]
    [MaxLength(20)]
    public string VersaoPolitica { get; set; } = string.Empty;
}

public class EsqueciSenhaDto
{
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;
}

public class RedefinirSenhaDto
{
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o código recebido por e-mail.")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "O código tem 6 números.")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a nova senha.")]
    [MinLength(10, ErrorMessage = "A senha deve ter pelo menos 10 caracteres.")]
    [MaxLength(200)]
    public string NovaSenha { get; set; } = string.Empty;
}

public record MensagemDto(string Mensagem);
