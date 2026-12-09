using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ParcelasController : ControllerBase
{
    private readonly IParcelaServico _servico;

    public ParcelasController(IParcelaServico servico)
    {
        _servico = servico;
    }

    // Contas a receber: use somenteVencidas=true para ver as parcelas em atraso.
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ContaReceberDto>>> Listar(
        [FromQuery] int? clienteId,
        [FromQuery] SituacaoParcela? situacao,
        [FromQuery] bool somenteVencidas,
        [FromQuery] DateOnly? vencimentoDe,
        [FromQuery] DateOnly? vencimentoAte,
        [FromQuery] int? limite) =>
        Ok(await _servico.ListarAsync(
            clienteId, situacao, somenteVencidas, vencimentoDe, vencimentoAte, limite));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ParcelaDto>> ObterPorId(int id) =>
        Ok(await _servico.ObterPorIdAsync(id));

    // Pagamento total ou parcial. 201 quando é novo; 200 se a chave de idempotência já foi usada.
    [HttpPost("{id:int}/pagamentos")]
    public async Task<ActionResult<ParcelaDto>> RegistrarPagamento(int id, PagamentoCriarDto dto)
    {
        var resultado = await _servico.RegistrarPagamentoAsync(id, dto);

        if (resultado.Criado)
            return CreatedAtAction(nameof(ObterPorId), new { id }, resultado.Dados);

        return Ok(resultado.Dados);
    }
}
