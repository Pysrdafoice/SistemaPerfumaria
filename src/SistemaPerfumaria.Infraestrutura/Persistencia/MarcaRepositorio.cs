using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.Aplicacao.Interfaces;
using SistemaPerfumaria.Dominio.Entidades;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.Infraestrutura.Persistencia;

public class MarcaRepositorio : IMarcaRepositorio
{
    private readonly AppDbContext _contexto;

    public MarcaRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<Marca>> ListarAsync() =>
        await _contexto.Marcas
            .AsNoTracking()
            .OrderBy(m => m.Nome)
            .ToListAsync();

    public async Task<Marca?> ObterPorIdAsync(int id) =>
        await _contexto.Marcas.FirstOrDefaultAsync(m => m.Id == id);

    public async Task<bool> NomeExisteAsync(string nome, int? ignorarId = null) =>
        await _contexto.Marcas.AnyAsync(m =>
            m.Nome == nome && (ignorarId == null || m.Id != ignorarId));

    public async Task<bool> PossuiProdutosAsync(int id) =>
        await _contexto.Produtos.AnyAsync(p => p.MarcaId == id);

    public async Task AdicionarAsync(Marca marca)
    {
        _contexto.Marcas.Add(marca);
        await _contexto.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Marca marca)
    {
        _contexto.Marcas.Update(marca);
        await _contexto.SaveChangesAsync();
    }

    public async Task RemoverAsync(Marca marca)
    {
        _contexto.Marcas.Remove(marca);
        await _contexto.SaveChangesAsync();
    }
}
