using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class PainelRepositorio : IPainelRepositorio
{
    private readonly AppDbContext _contexto;

    public PainelRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<ClienteComprasBase>> ListarComprasPorClienteAsync(
        DateTime? deUtc, DateTime? ateExclusivoUtc)
    {
        var consulta = _contexto.Vendas
            .AsNoTracking()
            .Where(v => v.ClienteId != null && v.Situacao != SituacaoVenda.Cancelada);

        if (deUtc.HasValue)
            consulta = consulta.Where(v => v.CriadoEm >= deUtc.Value);

        if (ateExclusivoUtc.HasValue)
            consulta = consulta.Where(v => v.CriadoEm < ateExclusivoUtc.Value);

        return await consulta
            .GroupBy(v => new { v.ClienteId, v.Cliente!.Nome })
            .Select(g => new ClienteComprasBase(
                g.Key.ClienteId!.Value,
                g.Key.Nome,
                g.Count(),
                g.Sum(v => v.ValorTotal),
                g.Max(v => v.CriadoEm)))
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ItemVendidoGrupo>> ListarItensVendidosPorGrupoAsync(
        DateTime? deUtc, DateTime? ateExclusivoUtc)
    {
        var consulta = _contexto.ItensVenda
            .AsNoTracking()
            .Where(i => i.Venda.Situacao != SituacaoVenda.Cancelada);

        if (deUtc.HasValue)
            consulta = consulta.Where(i => i.Venda.CriadoEm >= deUtc.Value);

        if (ateExclusivoUtc.HasValue)
            consulta = consulta.Where(i => i.Venda.CriadoEm < ateExclusivoUtc.Value);

        return await consulta
            .Select(i => new ItemVendidoGrupo(
                i.Produto.Categoria != null ? i.Produto.Categoria.Nome : null,
                i.Produto.Marca != null ? i.Produto.Marca.Nome : null,
                i.Quantidade,
                i.Quantidade * i.PrecoUnitario))
            .ToListAsync();
    }
}
