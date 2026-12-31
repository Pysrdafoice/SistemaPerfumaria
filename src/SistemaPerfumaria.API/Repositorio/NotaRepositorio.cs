using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class NotaRepositorio : INotaRepositorio
{
    private readonly AppDbContext _contexto;

    public NotaRepositorio(AppDbContext contexto) => _contexto = contexto;

    public async Task<IReadOnlyList<Nota>> ListarAsync(int? clienteId)
    {
        var consulta = _contexto.Notas
            .AsNoTracking()
            .Include(n => n.Cliente)
            .AsQueryable();

        if (clienteId.HasValue)
            consulta = consulta.Where(n => n.ClienteId == clienteId.Value);

        return await consulta
            .OrderByDescending(n => n.CriadoEm)
            .ThenByDescending(n => n.Id)
            .ToListAsync();
    }

    public Task<Nota?> ObterPorIdAsync(int id) =>
        _contexto.Notas.FirstOrDefaultAsync(n => n.Id == id);

    public void Adicionar(Nota nota) => _contexto.Notas.Add(nota);

    public void Remover(Nota nota) => _contexto.Notas.Remove(nota);
}
