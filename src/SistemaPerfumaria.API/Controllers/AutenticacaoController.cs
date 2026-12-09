using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutenticacaoController : ControllerBase
{
    private readonly IAutenticacaoServico _servico;

    public AutenticacaoController(IAutenticacaoServico servico)
    {
        _servico = servico;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginRespostaDto>> Login(LoginDto dto) =>
        Ok(await _servico.LoginAsync(dto));
}
