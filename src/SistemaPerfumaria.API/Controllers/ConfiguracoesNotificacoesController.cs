using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

// Nenhuma rota recebe id: a configuração é sempre a do usuário do token.
[Authorize]
[ApiController]
[Route("api/configuracoes-notificacoes")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class ConfiguracoesNotificacoesController : ControllerBase
{
    private readonly IConfiguracaoNotificacaoServico _servico;
    private readonly IResumoDiarioServico _resumo;

    public ConfiguracoesNotificacoesController(IConfiguracaoNotificacaoServico servico, IResumoDiarioServico resumo)
    {
        _servico = servico;
        _resumo = resumo;
    }

    /// <summary>Preferências de notificação. No primeiro acesso, cria as padrão.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ConfiguracaoNotificacaoDto>> Obter(CancellationToken cancelamento) =>
        Ok(await _servico.ObterAsync(cancelamento));

    /// <summary>Situação dos últimos resumos diários da conta. Horários em UTC.</summary>
    [HttpGet("resumos")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PainelResumoDto>> Resumos(CancellationToken cancelamento) =>
        Ok(await _resumo.ObterPainelAsync(cancelamento));

    /// <summary>Grava as preferências, que valem a partir da próxima verificação automática.</summary>
    /// <remarks>Não apaga nem resolve os avisos que já existem.</remarks>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ConfiguracaoNotificacaoDto>> Atualizar(
        [FromBody] ConfiguracaoNotificacaoAtualizarDto dto, CancellationToken cancelamento) =>
        Ok(await _servico.AtualizarAsync(dto, cancelamento));

    /// <summary>Volta ao padrão: todos os avisos ligados, com 3 dias de antecedência.</summary>
    [HttpPost("restaurar-padrao")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ConfiguracaoNotificacaoDto>> RestaurarPadrao(CancellationToken cancelamento) =>
        Ok(await _servico.RestaurarPadraoAsync(cancelamento));
}
