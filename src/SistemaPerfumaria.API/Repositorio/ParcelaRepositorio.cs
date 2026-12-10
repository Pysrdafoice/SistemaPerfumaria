using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class ParcelaRepositorio : IParcelaRepositorio
{
    private readonly AppDbContext _contexto;

    public ParcelaRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<Parcela>> ListarAsync(
        int? clienteId,
        SituacaoParcela? situacao,
        bool somenteVencidas,
        DateOnly hoje,
        DateOnly? vencimentoDe,
        DateOnly? vencimentoAte,
        int limite)
    {
        var consulta = _contexto.Parcelas
            .AsNoTracking()
            .Include(p => p.Venda).ThenInclude(v => v.Cliente)
            .AsQueryable();

        if (clienteId.HasValue)
            consulta = consulta.Where(p => p.Venda.ClienteId == clienteId);

        if (situacao.HasValue)
            consulta = consulta.Where(p => p.Situacao == situacao);

        if (somenteVencidas)
            consulta = consulta.Where(p =>
                p.DataVencimento < hoje &&
                (p.Situacao == SituacaoParcela.Pendente || p.Situacao == SituacaoParcela.ParcialmentePaga));

        if (vencimentoDe.HasValue)
            consulta = consulta.Where(p => p.DataVencimento >= vencimentoDe);

        if (vencimentoAte.HasValue)
            consulta = consulta.Where(p => p.DataVencimento <= vencimentoAte);

        return await consulta
            .OrderBy(p => p.DataVencimento)
            .ThenBy(p => p.Id)
            .Take(limite)
            .ToListAsync();
    }

    public async Task<Parcela?> ObterPorIdAsync(int id) =>
        await _contexto.Parcelas
            .Include(p => p.Pagamentos)
            .Include(p => p.Venda).ThenInclude(v => v.Parcelas)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Id == id);
}
