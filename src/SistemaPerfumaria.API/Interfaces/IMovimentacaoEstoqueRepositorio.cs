using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

public interface IMovimentacaoEstoqueRepositorio
{
    Task<IReadOnlyList<MovimentacaoEstoque>> ListarAsync(
        int? produtoId,
        TipoMovimentacaoEstoque? tipo,
        DateTime? de,
        DateTime? ateExclusivo,
        int limite);

    Task<MovimentacaoEstoque?> ObterPorIdAsync(int id);
    Task<bool> ProdutoPossuiMovimentacoesAsync(int produtoId);
    void Adicionar(MovimentacaoEstoque movimentacao);
}
