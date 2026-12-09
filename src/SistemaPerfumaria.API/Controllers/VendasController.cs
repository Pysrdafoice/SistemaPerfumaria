using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class VendasController : ControllerBase
{
    private readonly IVendaServico _servico;

    public VendasController(IVendaServico servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<VendaResumoDto>>> Listar(
        [FromQuery] int? clienteId,
        [FromQuery] TipoVenda? tipo,
        [FromQuery] SituacaoVenda? situacao,
        [FromQuery] DateTime? de,
        [FromQuery] DateTime? ate,
        [FromQuery] int? limite) =>
        Ok(await _servico.ListarAsync(clienteId, tipo, situacao, de, ate, limite));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VendaDto>> ObterPorId(int id) =>
        Ok(await _servico.ObterPorIdAsync(id));

    // 201 quando a venda é nova; 200 com a venda já existente quando a chave de idempotência se repete.
    [HttpPost]
    public async Task<ActionResult<VendaDto>> Criar(VendaCriarDto dto)
    {
        var resultado = await _servico.CriarAsync(dto);

        if (resultado.Criado)
            return CreatedAtAction(nameof(ObterPorId), new { id = resultado.Dados.Id }, resultado.Dados);

        return Ok(resultado.Dados);
    }

    // Vendas não são editadas nem apagadas. O cancelamento só vale para venda sem pagamento.
    [HttpPost("{id:int}/cancelar")]
    public async Task<ActionResult<VendaDto>> Cancelar(int id, VendaCancelarDto dto) =>
        Ok(await _servico.CancelarAsync(id, dto));
}
