using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AuditoriaController : ControllerBase
{
    private readonly IAuditoriaServico _servico;

    public AuditoriaController(IAuditoriaServico servico)
    {
        _servico = servico;
    }

    // Somente leitura: os registros de auditoria nunca são alterados nem apagados pela API.
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RegistroAuditoriaDto>>> Listar(
        [FromQuery] string? entidade,
        [FromQuery] int? entidadeId,
        [FromQuery] int? limite) =>
        Ok(await _servico.ListarAsync(entidade, entidadeId, limite));
}
