using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.Aplicacao.Interfaces;

public interface IFinanceiroRepositorio
{
    /// <summary>Dinheiro recebido por dia (pela data do pagamento).</summary>
    Task<IReadOnlyList<TotalDiario>> ObterRecebimentosDiariosAsync(DateOnly de, DateOnly ate);

    Task<IReadOnlyList<TotalPorForma>> ObterRecebimentosPorFormaAsync(DateOnly de, DateOnly ate);

    /// <summary>Vendas não canceladas criadas entre dois instantes UTC.</summary>
    Task<IReadOnlyList<VendaDia>> ListarVendasNaoCanceladasAsync(DateTime deUtc, DateTime ateExclusivoUtc);

    /// <summary>Pagamentos do período, com parcela, venda e cliente, em ordem cronológica.</summary>
    Task<IReadOnlyList<Pagamento>> ListarPagamentosAsync(DateOnly de, DateOnly ate, int limite);

    /// <summary>Saldo em aberto de todas as parcelas pendentes ou parcialmente pagas.</summary>
    Task<decimal> SomarContasAReceberAsync();

    /// <summary>Saldo em aberto das parcelas vencidas antes de hoje.</summary>
    Task<decimal> SomarContasEmAtrasoAsync(DateOnly hoje);
}
