using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.API.Interfaces;

public interface IProdutoServico
{
    Task<IReadOnlyList<ProdutoDto>> ListarAsync(int? categoriaId, int? marcaId, string? busca);
    Task<ProdutoDto> ObterPorIdAsync(int id);
    Task<ProdutoDto> CriarAsync(ProdutoSalvarDto dto);
    Task<ProdutoDto> AtualizarAsync(int id, ProdutoSalvarDto dto);
    Task ExcluirAsync(int id);
}
