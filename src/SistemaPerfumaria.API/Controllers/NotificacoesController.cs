using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

// Não há rota de criação: as notificações nascem das regras do servidor.
[Authorize]
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class NotificacoesController : ControllerBase
{
    private readonly INotificacaoServico _servico;

    public NotificacoesController(INotificacaoServico servico)
    {
        _servico = servico;
    }

    /// <summary>Histórico de notificações, da mais nova para a mais antiga, inclusive as resolvidas.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PaginaDto<NotificacaoDto>>> Listar(
        [FromQuery] NotificacaoFiltroDto filtro, CancellationToken cancelamento) =>
        Ok(await _servico.ListarAsync(filtro, cancelamento));

    /// <summary>Não lidas cuja pendência ainda existe: o conteúdo do painel do sino.</summary>
    /// <param name="pagina">Página, começando em 1.</param>
    /// <param name="tamanhoPagina">Itens por página, de 1 a 100.</param>
    /// <param name="cancelamento">Preenchido pelo servidor.</param>
    [HttpGet("nao-lidas")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginaDto<NotificacaoDto>>> ListarNaoLidas(
        [FromQuery] int pagina = 1, [FromQuery] int tamanhoPagina = 20, CancellationToken cancelamento = default) =>
        Ok(await _servico.ListarNaoLidasAsync(pagina, tamanhoPagina, cancelamento));

    /// <summary>Número do sino: não lidas cuja pendência ainda existe.</summary>
    [HttpGet("contador")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ContadorNotificacoesDto>> Contar(CancellationToken cancelamento) =>
        Ok(await _servico.ContarNaoLidasAsync(cancelamento));

    /// <summary>Uma notificação pelo id.</summary>
    /// <param name="id">Id da notificação.</param>
    /// <param name="cancelamento">Preenchido pelo servidor.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<NotificacaoDto>> ObterPorId(int id, CancellationToken cancelamento) =>
        Ok(await _servico.ObterPorIdAsync(id, cancelamento));

    /// <summary>Marca uma notificação como lida. Repetir não muda a data da primeira leitura.</summary>
    /// <param name="id">Id da notificação.</param>
    /// <param name="cancelamento">Preenchido pelo servidor.</param>
    [HttpPatch("{id:int}/ler")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Ler(int id, CancellationToken cancelamento)
    {
        await _servico.MarcarComoLidaAsync(id, cancelamento);
        return NoContent();
    }

    /// <summary>Marca como lidas todas as notificações do usuário.</summary>
    [HttpPatch("ler-todas")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> LerTodas(CancellationToken cancelamento)
    {
        await _servico.MarcarTodasComoLidasAsync(cancelamento);
        return NoContent();
    }
}
