using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PedidosCompraController : ControllerBase
{
    private readonly IPedidoCompraServico _servico;

    public PedidosCompraController(IPedidoCompraServico servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PedidoCompraDto>>> Listar(
        [FromQuery] int? marcaId,
        [FromQuery] FiltroPedidoCompra filtro,
        [FromQuery] int? limite) =>
        Ok(await _servico.ListarAsync(marcaId, filtro, limite));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PedidoCompraDto>> ObterPorId(int id) =>
        Ok(await _servico.ObterPorIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<PedidoCompraDto>> Criar(PedidoCompraCriarDto dto)
    {
        var pedido = await _servico.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = pedido.Id }, pedido);
    }

    /// <summary>Registra o pagamento do boleto do pedido (com multa e juros, se houver).</summary>
    [HttpPost("{id:int}/pagar")]
    public async Task<ActionResult<PedidoCompraDto>> Pagar(int id, PagarPedidoCompraDto dto) =>
        Ok(await _servico.PagarAsync(id, dto));
}
