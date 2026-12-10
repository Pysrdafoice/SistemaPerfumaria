using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class RegistroAuditoriaRepositorio : IRegistroAuditoriaRepositorio
{
    private readonly AppDbContext _contexto;

    public RegistroAuditoriaRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<RegistroAuditoria>> ListarAsync(
        string? entidade, int? entidadeId, int limite)
    {
        var consulta = _contexto.RegistrosAuditoria
            .AsNoTracking()
            .Include(r => r.Usuario)
            .AsQueryable();

        if (entidade is not null)
            consulta = consulta.Where(r => r.Entidade == entidade);

        if (entidadeId.HasValue)
            consulta = consulta.Where(r => r.EntidadeId == entidadeId);

        return await consulta
            .OrderByDescending(r => r.CriadoEm)
            .ThenByDescending(r => r.Id)
            .Take(limite)
            .ToListAsync();
    }

    public void Adicionar(RegistroAuditoria registro) =>
        _contexto.RegistrosAuditoria.Add(registro);
}
