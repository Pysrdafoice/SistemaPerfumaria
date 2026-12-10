using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.Aplicacao.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class FinanceiroController : ControllerBase
{
    private readonly IFinanceiroServico _servico;

    public FinanceiroController(IFinanceiroServico servico)
    {
        _servico = servico;
    }

    // Painel financeiro. Sem datas: mês atual.
    [HttpGet("resumo")]
    public async Task<ActionResult<ResumoFinanceiroDto>> Resumo(
        [FromQuery] DateOnly? de,
        [FromQuery] DateOnly? ate) =>
        Ok(await _servico.ObterResumoAsync(de, ate));

    // Extrato semanal ou mensal. Sem datas: últimas 8 semanas ou últimos 6 meses.
    [HttpGet("extrato")]
    public async Task<ActionResult<IReadOnlyList<ExtratoPeriodoDto>>> Extrato(
        [FromQuery] AgrupamentoExtrato? agrupamento,
        [FromQuery] DateOnly? de,
        [FromQuery] DateOnly? ate) =>
        Ok(await _servico.ListarPeriodosAsync(agrupamento, de, ate));

    // Extrato detalhado, em ordem cronológica, com saldo acumulado. Sem datas: mês atual.
    [HttpGet("lancamentos")]
    public async Task<ActionResult<IReadOnlyList<LancamentoDto>>> Lancamentos(
        [FromQuery] DateOnly? de,
        [FromQuery] DateOnly? ate) =>
        Ok(await _servico.ListarLancamentosAsync(de, ate));
}
