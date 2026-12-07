using SistemaPerfumaria.Aplicacao.DTOs;

namespace SistemaPerfumaria.Aplicacao.Interfaces;

public interface IProdutoServico
{
    Task<IReadOnlyList<ProdutoDto>> ListarAsync();
    Task<ProdutoDto> ObterPorIdAsync(int id);
    Task<ProdutoDto> CriarAsync(ProdutoSalvarDto dto);
    Task<ProdutoDto> AtualizarAsync(int id, ProdutoSalvarDto dto);
    Task ExcluirAsync(int id);
}
