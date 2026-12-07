using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.Aplicacao.Interfaces;
using SistemaPerfumaria.Dominio.Entidades;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.Infraestrutura.Persistencia;

public class ProdutoRepositorio : IProdutoRepositorio
{
    private readonly AppDbContext _contexto;

    public ProdutoRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<Produto>> ListarAsync() =>
        await _contexto.Produtos
            .AsNoTracking()
            .Include(p => p.Marca)
            .OrderBy(p => p.Nome)
            .ToListAsync();

    public async Task<Produto?> ObterPorIdAsync(int id) =>
        await _contexto.Produtos
            .Include(p => p.Marca)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<bool> CodigoInternoExisteAsync(string codigoInterno, int? ignorarId = null) =>
        await _contexto.Produtos.AnyAsync(p =>
            p.CodigoInterno == codigoInterno && (ignorarId == null || p.Id != ignorarId));

    public async Task AdicionarAsync(Produto produto)
    {
        _contexto.Produtos.Add(produto);
        await _contexto.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Produto produto)
    {
        _contexto.Produtos.Update(produto);
        await _contexto.SaveChangesAsync();
    }

    public async Task RemoverAsync(Produto produto)
    {
        _contexto.Produtos.Remove(produto);
        await _contexto.SaveChangesAsync();
    }
}
