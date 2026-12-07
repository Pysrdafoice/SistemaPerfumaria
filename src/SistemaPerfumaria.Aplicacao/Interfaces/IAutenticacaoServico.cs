using SistemaPerfumaria.Aplicacao.DTOs;

namespace SistemaPerfumaria.Aplicacao.Interfaces;

public interface IAutenticacaoServico
{
    Task<LoginRespostaDto> LoginAsync(LoginDto dto);
}
