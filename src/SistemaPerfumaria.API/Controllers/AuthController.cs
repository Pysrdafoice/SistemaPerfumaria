using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

[ApiController]
[AllowAnonymous]
[EnableRateLimiting(PoliticasDeLimite.Autenticacao)]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginRespostaDto>> Login([FromBody] LoginDto dto) =>
        Ok(await _authService.LoginAsync(dto));

    [HttpPost("cadastrar")]
    public async Task<ActionResult<LoginRespostaDto>> Cadastrar([FromBody] CadastroUsuarioDto dto) =>
        Ok(await _authService.CadastrarAsync(dto));

    /// <summary>Sempre responde igual, exista ou não o e-mail, para não revelar quem tem conta.</summary>
    [HttpPost("esqueci-senha")]
    public async Task<ActionResult<MensagemDto>> EsqueciSenha([FromBody] EsqueciSenhaDto dto)
    {
        // Tempo mínimo igual para todos: a demora também revelaria quem tem conta.
        var tempoMinimo = Task.Delay(TimeSpan.FromSeconds(1));
        await _authService.SolicitarRecuperacaoSenhaAsync(dto);
        await tempoMinimo;

        return Ok(new MensagemDto(
            "Se este e-mail estiver cadastrado, enviamos um código de 6 números. Ele vale por 15 minutos."));
    }

    [HttpPost("redefinir-senha")]
    public async Task<ActionResult<MensagemDto>> RedefinirSenha([FromBody] RedefinirSenhaDto dto)
    {
        await _authService.RedefinirSenhaAsync(dto);
        return Ok(new MensagemDto("Senha alterada. Entre com a nova senha."));
    }
}
