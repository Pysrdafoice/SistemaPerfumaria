using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.API.Interfaces;

public interface IClienteServico
{
    Task<List<ClienteDto>> ListarAsync(string? busca);
    Task<ClienteDto> ObterPorIdAsync(int id);
    Task<ClienteDto> CriarAsync(ClienteSalvarDto dto);
    Task<ClienteDto> AtualizarAsync(int id, ClienteSalvarDto dto);
    Task ExcluirAsync(int id);
}
