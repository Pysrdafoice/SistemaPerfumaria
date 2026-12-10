using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.DTOs;

// Resultados de consultas agregadas feitas pelo repositório.
public record TotalDiario(DateOnly Data, decimal Valor);
public record TotalPorForma(FormaPagamento Forma, decimal Valor);
public record VendaDia(DateTime CriadoEm, decimal ValorTotal);

/// <summary>
/// Faturamento é somente o dinheiro recebido no período. TotalVendido, ContasAReceber e
/// ContasEmAtraso são informativos e não entram no faturamento nem no saldo.
/// </summary>
public record ResumoFinanceiroDto(
    DateOnly De,
    DateOnly Ate,
    decimal Faturamento,
    decimal Despesas,
    decimal Saldo,
    decimal TotalVendido,
    int QuantidadeVendas,
    decimal ContasAReceber,
    decimal ContasEmAtraso,
    IReadOnlyList<TotalPorForma> RecebidoPorForma);

public record ExtratoPeriodoDto(
    DateOnly Inicio,
    DateOnly Fim,
    decimal Faturamento,
    decimal Despesas,
    decimal Saldo,
    decimal TotalVendido,
    int QuantidadeVendas);

/// <summary>Valor é sempre positivo; o Tipo indica se entrou ou saiu dinheiro.</summary>
public record LancamentoDto(
    DateOnly Data,
    DateTime CriadoEm,
    TipoLancamento Tipo,
    string Descricao,
    decimal Valor,
    decimal SaldoAcumulado,
    int? VendaId,
    int? DespesaId);
