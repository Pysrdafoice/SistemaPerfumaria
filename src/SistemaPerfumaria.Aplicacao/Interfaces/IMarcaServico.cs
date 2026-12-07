using SistemaPerfumaria.Aplicacao.DTOs;

namespace SistemaPerfumaria.Aplicacao.Interfaces;

public interface IMarcaServico
{
    Task<IReadOnlyList<MarcaDto>> ListarAsync();
    Task<MarcaDto> ObterPorIdAsync(int id);
    Task<MarcaDto> CriarAsync(MarcaSalvarDto dto);
    Task<MarcaDto> AtualizarAsync(int id, MarcaSalvarDto dto);
    Task ExcluirAsync(int id);
}
