using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class MovimentacaoEstoqueRepositorio : IMovimentacaoEstoqueRepositorio
{
    private readonly AppDbContext _contexto;

    public MovimentacaoEstoqueRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<MovimentacaoEstoque>> ListarAsync(
        int? produtoId,
        TipoMovimentacaoEstoque? tipo,
        DateTime? de,
        DateTime? ateExclusivo,
        int limite)
    {
        var consulta = _contexto.MovimentacoesEstoque
            .AsNoTracking()
            .Include(m => m.Produto)
            .Include(m => m.Usuario)
            .AsQueryable();

        if (produtoId.HasValue)
            consulta = consulta.Where(m => m.ProdutoId == produtoId);

        if (tipo.HasValue)
            consulta = consulta.Where(m => m.Tipo == tipo);

        if (de.HasValue)
            consulta = consulta.Where(m => m.CriadoEm >= de);

        if (ateExclusivo.HasValue)
            consulta = consulta.Where(m => m.CriadoEm < ateExclusivo);

        return await consulta
            .OrderByDescending(m => m.CriadoEm)
            .ThenByDescending(m => m.Id)
            .Take(limite)
            .ToListAsync();
    }

    public async Task<MovimentacaoEstoque?> ObterPorIdAsync(int id) =>
        await _contexto.MovimentacoesEstoque
            .AsNoTracking()
            .Include(m => m.Produto)
            .Include(m => m.Usuario)
            .FirstOrDefaultAsync(m => m.Id == id);

    public async Task<bool> ProdutoPossuiMovimentacoesAsync(int produtoId) =>
        await _contexto.MovimentacoesEstoque.AnyAsync(m => m.ProdutoId == produtoId);

    public void Adicionar(MovimentacaoEstoque movimentacao) =>
        _contexto.MovimentacoesEstoque.Add(movimentacao);
}
