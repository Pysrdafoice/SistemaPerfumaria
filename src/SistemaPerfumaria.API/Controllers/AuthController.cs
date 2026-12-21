using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginRespostaDto>> Login([FromBody] LoginDto dto) =>
        Ok(await _authService.LoginAsync(dto));

    [AllowAnonymous]
    [HttpPost("cadastrar")]
    public async Task<ActionResult<LoginRespostaDto>> Cadastrar([FromBody] CadastroUsuarioDto dto) =>
        Ok(await _authService.CadastrarAsync(dto));
}
