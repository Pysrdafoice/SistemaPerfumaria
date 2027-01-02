using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Servicos;

namespace SistemaPerfumaria.API.Controllers;

/// <summary>
/// Chamado por um agendador externo, que acorda a API suspensa. Não usa login: exige um segredo só dele
/// (Notificacoes:SegredoAgendador) no cabeçalho X-Agendador-Segredo. Sem o segredo configurado, fica fechado.
/// </summary>
[ApiController]
[AllowAnonymous]
[EnableRateLimiting(PoliticasDeLimite.Autenticacao)]
[Route("api/agendador")]
public class AgendadorController : ControllerBase
{
    private const string Cabecalho = "X-Agendador-Segredo";
    private const int ExecucoesNaLista = 30;

    private readonly NotificacaoOptions _opcoes;
    private readonly TimeProvider _relogio;

    public AgendadorController(IOptions<NotificacaoOptions> opcoes, TimeProvider relogio)
    {
        _opcoes = opcoes.Value;
        _relogio = relogio;
    }

    /// <summary>
    /// Envia os resumos de hoje que ainda faltam. Pode ser chamado várias vezes: cada conta recebe no máximo
    /// um por dia, e antes do horário configurado nada é enviado.
    /// </summary>
    [HttpPost("resumo-diario")]
    public async Task<ActionResult<ResultadoAgendadorDto>> EnviarResumos([FromServices] ExecutorResumos executor)
    {
        Segredo.Exigir(Request, Cabecalho, _opcoes.SegredoAgendador);

        var resultado = await executor.ExecutarAsync(OrigemExecucao.Agendador);
        return Ok(ResultadoAgendadorDto.De(resultado, _opcoes, _relogio.GetUtcNow().UtcDateTime));
    }

    /// <summary>Últimas execuções, da mais nova para a mais antiga. Só totais e motivos, sem dados das contas.</summary>
    [HttpGet("execucoes")]
    public async Task<ActionResult<IEnumerable<ExecucaoResumoDto>>> Execucoes(
        [FromServices] IExecucaoResumoRepositorio execucoes, CancellationToken cancelamento)
    {
        Segredo.Exigir(Request, Cabecalho, _opcoes.SegredoAgendador);

        var recentes = await execucoes.ListarRecentesAsync(ExecucoesNaLista, cancelamento);
        return Ok(recentes.Select(e => ExecucaoResumoDto.De(e, _opcoes)));
    }
}
