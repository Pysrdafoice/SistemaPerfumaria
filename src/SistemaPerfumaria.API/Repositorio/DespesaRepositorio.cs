using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.Aplicacao.DTOs;
using SistemaPerfumaria.Aplicacao.Interfaces;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Repositorio;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.Infraestrutura.Persistencia;

public class DespesaRepositorio : IDespesaRepositorio
{
    private readonly AppDbContext _contexto;

    public DespesaRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<Despesa>> ListarAsync(
        DateOnly? de, DateOnly? ate, string? busca, int limite)
    {
        var consulta = _contexto.Despesas.AsNoTracking().AsQueryable();

        if (de.HasValue)
            consulta = consulta.Where(d => d.DataDespesa >= de);

        if (ate.HasValue)
            consulta = consulta.Where(d => d.DataDespesa <= ate);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = PadraoBusca.Contendo(busca.Trim());
            consulta = consulta.Where(d => EF.Functions.ILike(d.Descricao, termo));
        }

        return await consulta
            .OrderByDescending(d => d.DataDespesa)
            .ThenByDescending(d => d.Id)
            .Take(limite)
            .ToListAsync();
    }

    public async Task<Despesa?> ObterPorIdAsync(int id) =>
        await _contexto.Despesas.FirstOrDefaultAsync(d => d.Id == id);

    public async Task<IReadOnlyList<TotalDiario>> ObterTotaisDiariosAsync(DateOnly de, DateOnly ate) =>
        await _contexto.Despesas
            .Where(d => d.DataDespesa >= de && d.DataDespesa <= ate)
            .GroupBy(d => d.DataDespesa)
            .Select(g => new TotalDiario(g.Key, g.Sum(d => d.Valor)))
            .ToListAsync();

    public void Adicionar(Despesa despesa) => _contexto.Despesas.Add(despesa);

    public void Remover(Despesa despesa) => _contexto.Despesas.Remove(despesa);
}
