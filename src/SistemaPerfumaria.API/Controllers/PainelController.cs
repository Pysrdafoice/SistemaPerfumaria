using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PainelController : ControllerBase
{
    private readonly IPainelServico _servico;

    public PainelController(IPainelServico servico)
    {
        _servico = servico;
    }

    // Clientes que mais compram. Sem datas: todo o período. Sem limite: 10.
    [HttpGet("ranking-clientes")]
    public async Task<ActionResult<IReadOnlyList<RankingClienteDto>>> RankingClientes(
        [FromQuery] DateOnly? de,
        [FromQuery] DateOnly? ate,
        [FromQuery] int? limite) =>
        Ok(await _servico.ObterRankingClientesAsync(de, ate, limite));

    // Vendas por categoria e por marca, para os gráficos de pizza. Sem datas: todo o período.
    [HttpGet("vendas-por-grupo")]
    public async Task<ActionResult<VendasPorGrupoDto>> VendasPorGrupo(
        [FromQuery] DateOnly? de,
        [FromQuery] DateOnly? ate) =>
        Ok(await _servico.ObterVendasPorGrupoAsync(de, ate));
}
