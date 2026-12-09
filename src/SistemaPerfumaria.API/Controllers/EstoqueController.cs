using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class EstoqueController : ControllerBase
{
    private readonly IEstoqueServico _servico;

    public EstoqueController(IEstoqueServico servico)
    {
        _servico = servico;
    }

    [HttpPost("entrada")]
    public async Task<ActionResult<MovimentacaoEstoqueDto>> Entrada(MovimentarEstoqueDto dto)
    {
        var movimentacao = await _servico.RegistrarEntradaAsync(dto);
        return CreatedAtAction(nameof(ObterMovimentacao), new { id = movimentacao.Id }, movimentacao);
    }

    [HttpPost("saida")]
    public async Task<ActionResult<MovimentacaoEstoqueDto>> Saida(MovimentarEstoqueDto dto)
    {
        var movimentacao = await _servico.RegistrarSaidaAsync(dto);
        return CreatedAtAction(nameof(ObterMovimentacao), new { id = movimentacao.Id }, movimentacao);
    }

    [HttpPost("ajuste")]
    public async Task<ActionResult<MovimentacaoEstoqueDto>> Ajuste(AjusteEstoqueDto dto)
    {
        var movimentacao = await _servico.RegistrarAjusteAsync(dto);
        return CreatedAtAction(nameof(ObterMovimentacao), new { id = movimentacao.Id }, movimentacao);
    }

    [HttpGet("movimentacoes")]
    public async Task<ActionResult<IReadOnlyList<MovimentacaoEstoqueDto>>> ListarMovimentacoes(
        [FromQuery] int? produtoId,
        [FromQuery] TipoMovimentacaoEstoque? tipo,
        [FromQuery] DateTime? de,
        [FromQuery] DateTime? ate,
        [FromQuery] int? limite) =>
        Ok(await _servico.ListarMovimentacoesAsync(produtoId, tipo, de, ate, limite));

    [HttpGet("movimentacoes/{id:int}")]
    public async Task<ActionResult<MovimentacaoEstoqueDto>> ObterMovimentacao(int id) =>
        Ok(await _servico.ObterMovimentacaoAsync(id));

    [HttpGet("alertas")]
    public async Task<ActionResult<IReadOnlyList<AlertaEstoqueDto>>> Alertas() =>
        Ok(await _servico.ListarAlertasAsync());
}
