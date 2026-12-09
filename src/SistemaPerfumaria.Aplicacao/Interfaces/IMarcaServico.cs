using SistemaPerfumaria.Aplicacao.DTOs;

namespace SistemaPerfumaria.Aplicacao.Interfaces;

public interface IMarcaServico
{
    Task<List<MarcaDto>> ListarAsync();
    Task<MarcaDto> ObterPorIdAsync(int id);
    Task<MarcaDto> CriarAsync(MarcaDto dto);
    Task<MarcaDto> AtualizarAsync(int id, MarcaDto dto);
    Task ExcluirAsync(int id);
}
