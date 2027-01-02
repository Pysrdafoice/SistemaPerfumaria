using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.API.Interfaces;

public interface IAuthService
{
    /// <summary>Cria a conta e envia o link de confirmação. A conta só entra depois de confirmar o e-mail.</summary>
    Task<CadastroRespostaDto> CadastrarAsync(CadastroUsuarioDto dto);
    Task<LoginRespostaDto> LoginAsync(LoginDto dto);

    /// <summary>
    /// Envia por e-mail um código de 6 dígitos para criar nova senha. Não informa se o e-mail existe.
    /// </summary>
    Task SolicitarRecuperacaoSenhaAsync(EsqueciSenhaDto dto);

    /// <summary>Troca a senha usando o código recebido por e-mail.</summary>
    Task RedefinirSenhaAsync(RedefinirSenhaDto dto);

    /// <summary>Registra que o usuário aceitou a versão vigente da Política de Privacidade.</summary>
    Task AceitarPoliticaAsync(int usuarioId, string versaoPolitica);
}
