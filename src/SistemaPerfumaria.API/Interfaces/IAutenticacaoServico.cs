using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.API.Interfaces;

public interface IAutenticacaoServico
{
    Task<LoginRespostaDto> LoginAsync(LoginDto dto);
}
