using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AcertosController : ControllerBase
{
    private readonly IAcertoServico _servico;

    public AcertosController(IAcertoServico servico)
    {
        _servico = servico;
    }

    // Acerto do mês por marca. Sem ano e mês: mês atual.
    [HttpGet("mensal")]
    public async Task<ActionResult<AcertoMensalDto>> Mensal(
        [FromQuery] int? ano,
        [FromQuery] int? mes) =>
        Ok(await _servico.ObterMensalAsync(ano, mes));
}
