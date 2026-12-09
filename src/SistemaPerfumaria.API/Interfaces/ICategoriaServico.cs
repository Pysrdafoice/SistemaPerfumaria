using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.API.Interfaces;

public interface ICategoriaServico
{
    Task<IReadOnlyList<CategoriaDto>> ListarAsync();
    Task<CategoriaDto> ObterPorIdAsync(int id);
    Task<CategoriaDto> CriarAsync(CategoriaSalvarDto dto);
    Task<CategoriaDto> AtualizarAsync(int id, CategoriaSalvarDto dto);
    Task ExcluirAsync(int id);
}
