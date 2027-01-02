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
    private readonly IVerificacaoEmailServico _verificacao;

    public AuthController(IAuthService authService, IVerificacaoEmailServico verificacao)
    {
        _authService = authService;
        _verificacao = verificacao;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginRespostaDto>> Login([FromBody] LoginDto dto) =>
        Ok(await _authService.LoginAsync(dto));

    [HttpPost("cadastrar")]
    public async Task<ActionResult<CadastroRespostaDto>> Cadastrar([FromBody] CadastroUsuarioDto dto) =>
        Ok(await _authService.CadastrarAsync(dto));

    /// <summary>Confirma o e-mail com o token do link. Não inicia sessão.</summary>
    [HttpPost("confirmar-email")]
    public async Task<ActionResult<MensagemDto>> ConfirmarEmail([FromBody] ConfirmarEmailDto dto)
    {
        await _verificacao.ConfirmarAsync(dto.Token);
        return Ok(new MensagemDto("Sua conta está liberada. Entre com seu e-mail e sua senha."));
    }

    /// <summary>
    /// Sempre responde igual, exista ou não o cadastro. Cada conta recebe no máximo um link por minuto e cinco por hora.
    /// </summary>
    [HttpPost("reenviar-confirmacao")]
    public async Task<ActionResult<MensagemDto>> ReenviarConfirmacao([FromBody] ReenviarConfirmacaoDto dto)
    {
        // Mesmo motivo da recuperação de senha: a demora também revelaria quem tem conta.
        var tempoMinimo = Task.Delay(TimeSpan.FromSeconds(1));
        await _verificacao.ReenviarAsync(dto.Email);
        await tempoMinimo;

        return Ok(new MensagemDto(
            "Se houver um cadastro aguardando confirmação neste e-mail, enviaremos um novo link. " +
            "O limite é de um por minuto e cinco por hora."));
    }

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
