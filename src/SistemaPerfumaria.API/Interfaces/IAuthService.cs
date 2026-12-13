using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.API.Interfaces;

public interface IAuthService
{
    Task<LoginRespostaDto> CadastrarAsync(CadastroUsuarioDto dto);
    Task<LoginRespostaDto> LoginAsync(LoginDto dto);
}
