using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class ProdutoRepositorio : IProdutoRepositorio
{
    private readonly AppDbContext _contexto;

    public ProdutoRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<Produto>> ListarAsync(int? categoriaId, int? marcaId, string? busca)
    {
        var consulta = _contexto.Produtos
            .AsNoTracking()
            .Include(p => p.Marca)
            .Include(p => p.Categoria)
            .AsQueryable();

        if (categoriaId.HasValue)
            consulta = consulta.Where(p => p.CategoriaId == categoriaId);

        if (marcaId.HasValue)
            consulta = consulta.Where(p => p.MarcaId == marcaId);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            consulta = consulta.Where(p =>
                p.Nome.Contains(termo) ||
                (p.CodigoInterno != null && p.CodigoInterno.Contains(termo)) ||
                (p.CodigoCatalogo != null && p.CodigoCatalogo.Contains(termo)));
        }

        return await consulta.OrderBy(p => p.Nome).ToListAsync();
    }

    public async Task<IReadOnlyList<Produto>> ListarEstoqueBaixoAsync() =>
        await _contexto.Produtos
            .AsNoTracking()
            .Include(p => p.Marca)
            .Include(p => p.Categoria)
            .Where(p => p.Ativo && p.QuantidadeEstoque <= Produto.LimiteEstoqueBaixo)
            .OrderBy(p => p.QuantidadeEstoque)
            .ThenBy(p => p.Nome)
            .ToListAsync();

    public async Task<IReadOnlyList<Produto>> ObterPorIdsAsync(IReadOnlyCollection<int> ids) =>
        await _contexto.Produtos
            .Where(p => ids.Contains(p.Id))
            .ToListAsync();

    public async Task<Produto?> ObterPorIdAsync(int id) =>
        await _contexto.Produtos
            .Include(p => p.Marca)
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<bool> CodigoInternoExisteAsync(string codigoInterno, int? ignorarId = null) =>
        await _contexto.Produtos.AnyAsync(p =>
            p.CodigoInterno == codigoInterno && (ignorarId == null || p.Id != ignorarId));

    public void Adicionar(Produto produto) => _contexto.Produtos.Add(produto);

    public void Remover(Produto produto) => _contexto.Produtos.Remove(produto);
}
