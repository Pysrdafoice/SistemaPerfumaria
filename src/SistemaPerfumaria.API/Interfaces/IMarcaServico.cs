using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.API.Interfaces;

public interface IMarcaServico
{
    Task<List<MarcaDto>> ListarAsync();
    Task<MarcaDto> ObterPorIdAsync(int id);
    Task<MarcaDto> CriarAsync(MarcaSalvarDto dto);
    Task<MarcaDto> AtualizarAsync(int id, MarcaSalvarDto dto);
    Task ExcluirAsync(int id);
}
