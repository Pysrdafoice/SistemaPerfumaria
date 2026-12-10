using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.Aplicacao.Interfaces;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.Infraestrutura.Persistencia;

public class FinanceiroRepositorio : IFinanceiroRepositorio
{
    private readonly AppDbContext _contexto;

    public FinanceiroRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<TotalDiario>> ObterRecebimentosDiariosAsync(DateOnly de, DateOnly ate) =>
        await _contexto.Pagamentos
            .Where(p => p.DataPagamento >= de && p.DataPagamento <= ate)
            .GroupBy(p => p.DataPagamento)
            .Select(g => new TotalDiario(g.Key, g.Sum(p => p.Valor)))
            .ToListAsync();

    public async Task<IReadOnlyList<TotalPorForma>> ObterRecebimentosPorFormaAsync(DateOnly de, DateOnly ate) =>
        await _contexto.Pagamentos
            .Where(p => p.DataPagamento >= de && p.DataPagamento <= ate)
            .GroupBy(p => p.Forma)
            .Select(g => new TotalPorForma(g.Key, g.Sum(p => p.Valor)))
            .ToListAsync();

    public async Task<IReadOnlyList<VendaDia>> ListarVendasNaoCanceladasAsync(
        DateTime deUtc, DateTime ateExclusivoUtc) =>
        await _contexto.Vendas
            .Where(v => v.Situacao != SituacaoVenda.Cancelada
                        && v.CriadoEm >= deUtc
                        && v.CriadoEm < ateExclusivoUtc)
            .Select(v => new VendaDia(v.CriadoEm, v.ValorTotal))
            .ToListAsync();

    public async Task<IReadOnlyList<Pagamento>> ListarPagamentosAsync(DateOnly de, DateOnly ate, int limite) =>
        await _contexto.Pagamentos
            .AsNoTracking()
            .Include(p => p.Parcela).ThenInclude(pa => pa.Venda).ThenInclude(v => v.Cliente)
            .Where(p => p.DataPagamento >= de && p.DataPagamento <= ate)
            .OrderBy(p => p.DataPagamento)
            .ThenBy(p => p.Id)
            .Take(limite)
            .ToListAsync();

    public async Task<decimal> SomarContasAReceberAsync() =>
        await _contexto.Parcelas
            .Where(p => p.Situacao == SituacaoParcela.Pendente
                        || p.Situacao == SituacaoParcela.ParcialmentePaga)
            .SumAsync(p => p.Valor - p.ValorPago);

    public async Task<decimal> SomarContasEmAtrasoAsync(DateOnly hoje) =>
        await _contexto.Parcelas
            .Where(p => (p.Situacao == SituacaoParcela.Pendente
                         || p.Situacao == SituacaoParcela.ParcialmentePaga)
                        && p.DataVencimento < hoje)
            .SumAsync(p => p.Valor - p.ValorPago);
}
