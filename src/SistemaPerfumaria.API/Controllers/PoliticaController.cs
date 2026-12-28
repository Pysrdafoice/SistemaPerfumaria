using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class PoliticaController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUsuarioAtual _usuarioAtual;

    public PoliticaController(IAuthService authService, IUsuarioAtual usuarioAtual)
    {
        _authService = authService;
        _usuarioAtual = usuarioAtual;
    }

    /// <summary>Registra o aceite da Política de Privacidade vigente pelo usuário logado.</summary>
    [HttpPost("aceitar")]
    public async Task<IActionResult> Aceitar([FromBody] AceitePoliticaDto dto)
    {
        if (_usuarioAtual.Id is not int usuarioId)
            return Unauthorized();

        await _authService.AceitarPoliticaAsync(usuarioId, dto.VersaoPolitica);
        return NoContent();
    }
}
