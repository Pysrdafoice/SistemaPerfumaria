using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class CategoriaRepositorio : ICategoriaRepositorio
{
    private readonly AppDbContext _contexto;

    public CategoriaRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<Categoria>> ListarAsync() =>
        await _contexto.Categorias
            .AsNoTracking()
            .OrderBy(c => c.Nome)
            .ToListAsync();

    public async Task<Categoria?> ObterPorIdAsync(int id) =>
        await _contexto.Categorias.FirstOrDefaultAsync(c => c.Id == id);

    public async Task<bool> NomeExisteAsync(string nome, int? ignorarId = null) =>
        await _contexto.Categorias.AnyAsync(c =>
            c.Nome.ToLower() == nome.ToLower() && (ignorarId == null || c.Id != ignorarId));

    public async Task<bool> PossuiProdutosAsync(int id) =>
        await _contexto.Produtos.AnyAsync(p => p.CategoriaId == id);

    public void Adicionar(Categoria categoria) => _contexto.Categorias.Add(categoria);

    public void Remover(Categoria categoria) => _contexto.Categorias.Remove(categoria);
}
