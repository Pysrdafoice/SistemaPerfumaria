using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.API.Interfaces;

public interface IConfiguracaoNegocioServico
{
    Task<ConfiguracaoNegocioDto?> ObterAsync();
    Task<ConfiguracaoNegocioDto> AtualizarAsync(ConfiguracaoNegocioAtualizarDto dto);
}
