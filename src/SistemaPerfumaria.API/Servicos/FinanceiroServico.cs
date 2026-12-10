using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Regras;
using SistemaPerfumaria.Aplicacao.Interfaces;


namespace SistemaPerfumaria.Aplicacao.Servicos;

public class FinanceiroServico : IFinanceiroServico
{
    private const int MaximoDiasPeriodo = 731;
    private const int MaximoLancamentos = 5000;

    private readonly IFinanceiroRepositorio _financeiro;
    private readonly IDespesaRepositorio _despesas;

    public FinanceiroServico(IFinanceiroRepositorio financeiro, IDespesaRepositorio despesas)
    {
        _financeiro = financeiro;
        _despesas = despesas;
    }

    // Sem datas: mês atual, do dia 1 até hoje.
    public async Task<ResumoFinanceiroDto> ObterResumoAsync(DateOnly? de, DateOnly? ate)
    {
        var hoje = HorarioBrasil.Hoje(DateTime.UtcNow);
        var inicio = de ?? new DateOnly(hoje.Year, hoje.Month, 1);
        var fim = ate ?? hoje;
        ValidarPeriodo(inicio, fim);

        var recebimentos = await _financeiro.ObterRecebimentosDiariosAsync(inicio, fim);
        var porForma = await _financeiro.ObterRecebimentosPorFormaAsync(inicio, fim);
        var despesas = await _despesas.ObterTotaisDiariosAsync(inicio, fim);
        var vendas = await ListarVendasDoPeriodoAsync(inicio, fim);
        var aReceber = await _financeiro.SomarContasAReceberAsync();
        var emAtraso = await _financeiro.SomarContasEmAtrasoAsync(hoje);

        var faturamento = recebimentos.Sum(r => r.Valor);
        var totalDespesas = despesas.Sum(d => d.Valor);

        return new ResumoFinanceiroDto(
            inicio,
            fim,
            faturamento,
            totalDespesas,
            faturamento - totalDespesas,
            vendas.Sum(v => v.ValorTotal),
            vendas.Count,
            aReceber,
            emAtraso,
            porForma);
    }

    // Sem datas: últimas 8 semanas (semana de segunda a domingo) ou últimos 6 meses.
    public async Task<IReadOnlyList<ExtratoPeriodoDto>> ListarPeriodosAsync(
        AgrupamentoExtrato? agrupamento, DateOnly? de, DateOnly? ate)
    {
        var tipo = agrupamento ?? AgrupamentoExtrato.Mes;
        var hoje = HorarioBrasil.Hoje(DateTime.UtcNow);
        var fim = ate ?? hoje;

        var inicio = de ?? (tipo == AgrupamentoExtrato.Semana
            ? InicioDaSemana(fim).AddDays(-49)
            : new DateOnly(fim.Year, fim.Month, 1).AddMonths(-5));

        ValidarPeriodo(inicio, fim);

        var recebimentos = await _financeiro.ObterRecebimentosDiariosAsync(inicio, fim);
        var despesas = await _despesas.ObterTotaisDiariosAsync(inicio, fim);
        var vendas = await ListarVendasDoPeriodoAsync(inicio, fim);

        var periodos = new List<ExtratoPeriodoDto>();
        var cursor = tipo == AgrupamentoExtrato.Semana
            ? InicioDaSemana(inicio)
            : new DateOnly(inicio.Year, inicio.Month, 1);

        while (cursor <= fim)
        {
            var fimDoPeriodo = tipo == AgrupamentoExtrato.Semana
                ? cursor.AddDays(6)
                : cursor.AddMonths(1).AddDays(-1);

            // O primeiro e o último período ficam limitados às datas pedidas.
            var periodoInicio = cursor < inicio ? inicio : cursor;
            var periodoFim = fimDoPeriodo > fim ? fim : fimDoPeriodo;

            var faturamento = recebimentos
                .Where(r => r.Data >= periodoInicio && r.Data <= periodoFim)
                .Sum(r => r.Valor);

            var totalDespesas = despesas
                .Where(d => d.Data >= periodoInicio && d.Data <= periodoFim)
                .Sum(d => d.Valor);

            var vendasDoPeriodo = vendas
                .Where(v =>
                {
                    var data = HorarioBrasil.ParaDataLocal(v.CriadoEm);
                    return data >= periodoInicio && data <= periodoFim;
                })
                .ToList();

            periodos.Add(new ExtratoPeriodoDto(
                periodoInicio,
                periodoFim,
                faturamento,
                totalDespesas,
                faturamento - totalDespesas,
                vendasDoPeriodo.Sum(v => v.ValorTotal),
                vendasDoPeriodo.Count));

            cursor = tipo == AgrupamentoExtrato.Semana ? cursor.AddDays(7) : cursor.AddMonths(1);
        }

        return periodos;
    }

    // Sem datas: mês atual. O saldo acumulado começa em zero no início do período.
    public async Task<IReadOnlyList<LancamentoDto>> ListarLancamentosAsync(DateOnly? de, DateOnly? ate)
    {
        var hoje = HorarioBrasil.Hoje(DateTime.UtcNow);
        var inicio = de ?? new DateOnly(hoje.Year, hoje.Month, 1);
        var fim = ate ?? hoje;
        ValidarPeriodo(inicio, fim);

        var pagamentos = await _financeiro.ListarPagamentosAsync(inicio, fim, MaximoLancamentos + 1);
        var despesas = await _despesas.ListarAsync(inicio, fim, null, MaximoLancamentos + 1);

        if (pagamentos.Count > MaximoLancamentos || despesas.Count > MaximoLancamentos)
            throw new InvalidOperationException("Há lançamentos demais no período. Reduza o intervalo.");

        var lancamentos = new List<(DateOnly Data, DateTime CriadoEm, TipoLancamento Tipo, int Id,
            string Descricao, decimal Valor, int? VendaId, int? DespesaId)>();

        foreach (var pagamento in pagamentos)
        {
            var parcela = pagamento.Parcela;
            var cliente = parcela.Venda.Cliente?.Nome;

            var descricao = $"Recebimento: parcela {parcela.Numero} da venda {parcela.VendaId} ({pagamento.Forma})";
            if (cliente is not null)
                descricao += $" - {cliente}";

            lancamentos.Add((pagamento.DataPagamento, pagamento.CriadoEm, TipoLancamento.Recebimento,
                pagamento.Id, descricao, pagamento.Valor, parcela.VendaId, null));
        }

        foreach (var despesa in despesas)
        {
            lancamentos.Add((despesa.DataDespesa, despesa.CriadoEm, TipoLancamento.Despesa,
                despesa.Id, despesa.Descricao, despesa.Valor, null, despesa.Id));
        }

        var saldo = 0m;
        var resultado = new List<LancamentoDto>();

        foreach (var item in lancamentos
            .OrderBy(l => l.Data)
            .ThenBy(l => l.CriadoEm)
            .ThenBy(l => l.Tipo)
            .ThenBy(l => l.Id))
        {
            saldo += item.Tipo == TipoLancamento.Recebimento ? item.Valor : -item.Valor;

            resultado.Add(new LancamentoDto(
                item.Data,
                item.CriadoEm,
                item.Tipo,
                item.Descricao,
                item.Valor,
                saldo,
                item.VendaId,
                item.DespesaId));
        }

        return resultado;
    }

    private async Task<IReadOnlyList<VendaDia>> ListarVendasDoPeriodoAsync(DateOnly inicio, DateOnly fim) =>
        await _financeiro.ListarVendasNaoCanceladasAsync(
            HorarioBrasil.InicioDoDiaUtc(inicio),
            HorarioBrasil.InicioDoDiaUtc(fim.AddDays(1)));

    // Semana de segunda a domingo.
    private static DateOnly InicioDaSemana(DateOnly data) =>
        data.AddDays(-(((int)data.DayOfWeek + 6) % 7));

    private static void ValidarPeriodo(DateOnly inicio, DateOnly fim)
    {
        if (inicio > fim)
            throw new InvalidOperationException("A data inicial não pode ser maior que a data final.");

        if (fim.DayNumber - inicio.DayNumber > MaximoDiasPeriodo)
            throw new InvalidOperationException("O período pode ter no máximo 2 anos.");
    }
}
