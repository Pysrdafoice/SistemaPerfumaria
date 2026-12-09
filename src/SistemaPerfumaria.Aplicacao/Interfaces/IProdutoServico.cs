using SistemaPerfumaria.Aplicacao.DTOs;

namespace SistemaPerfumaria.Aplicacao.Interfaces;

public interface IProdutoServico
{
    Task<IReadOnlyList<ProdutoDto>> ListarAsync();
    Task<ProdutoDto> ObterPorIdAsync(int id);
    Task<ProdutoDto> CriarAsync(ProdutoDto dto);
    Task<ProdutoDto> AtualizarAsync(int id, ProdutoDto dto);
    Task ExcluirAsync(int id);
}
