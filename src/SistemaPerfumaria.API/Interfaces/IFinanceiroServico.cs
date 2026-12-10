using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.Aplicacao.Interfaces;

public interface IFinanceiroServico
{
    Task<ResumoFinanceiroDto> ObterResumoAsync(DateOnly? de, DateOnly? ate);

    Task<IReadOnlyList<ExtratoPeriodoDto>> ListarPeriodosAsync(
        AgrupamentoExtrato? agrupamento, DateOnly? de, DateOnly? ate);

    Task<IReadOnlyList<LancamentoDto>> ListarLancamentosAsync(DateOnly? de, DateOnly? ate);
}
