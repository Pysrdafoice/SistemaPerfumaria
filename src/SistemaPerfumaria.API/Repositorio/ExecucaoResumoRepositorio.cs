using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class ExecucaoResumoRepositorio : IExecucaoResumoRepositorio
{
    private readonly AppDbContext _contexto;

    public ExecucaoResumoRepositorio(AppDbContext contexto) => _contexto = contexto;

    public Task<List<ExecucaoResumo>> ListarRecentesAsync(int quantidade, CancellationToken cancelamento = default) =>
        _contexto.ExecucoesResumo.AsNoTracking()
            .OrderByDescending(e => e.Id)
            .Take(quantidade)
            .ToListAsync(cancelamento);

    public void Adicionar(ExecucaoResumo execucao) => _contexto.ExecucoesResumo.Add(execucao);
}
