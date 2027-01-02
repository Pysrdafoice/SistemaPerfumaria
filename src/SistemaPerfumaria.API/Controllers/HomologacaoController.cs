using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Servicos;

namespace SistemaPerfumaria.API.Controllers;

/// <summary>
/// Ferramentas de teste. Em produção estas rotas não existem (ver SemHomologacao). Nos outros ambientes exigem
/// um segredo só delas (Homologacao:Segredo) no cabeçalho X-Homologacao-Segredo.
/// </summary>
[ApiController]
[AllowAnonymous]
[EnableRateLimiting(PoliticasDeLimite.Autenticacao)]
[Route("api/homologacao")]
public class HomologacaoController : ControllerBase
{
    private const string Cabecalho = "X-Homologacao-Segredo";
    private const int MaximoDeDias = 400;

    private readonly HomologacaoConfiguracao _configuracao;

    public HomologacaoController(HomologacaoConfiguracao configuracao) => _configuracao = configuracao;

    /// <summary>
    /// Processa o resumo diário agora, como se fosse o horário informado (em Brasília). Sem horário, vale o de agora
    /// ou, se ainda for cedo, o horário de envio de hoje. As regras são as mesmas do envio automático.
    /// </summary>
    [HttpPost("resumo-diario")]
    public async Task<ActionResult<ResultadoAgendadorDto>> ExecutarResumo(
        [FromBody] ExecucaoManualDto? pedido,
        [FromServices] ExecutorResumos executor,
        [FromServices] IOptions<NotificacaoOptions> opcoes,
        [FromServices] TimeProvider relogio)
    {
        Segredo.Exigir(Request, Cabecalho, _configuracao.Segredo);

        var regras = opcoes.Value;
        var agora = relogio.GetUtcNow().UtcDateTime;
        var momento = agora;

        if (pedido?.HorarioBrasilia is { } horario)
        {
            if (Math.Abs((horario - agora).TotalDays) > MaximoDeDias)
                throw new InvalidOperationException($"O horário simulado deve ficar a até {MaximoDeDias} dias de hoje.");
            momento = regras.ParaUtc(horario);
        }
        else if (regras.HoraLocal(agora) < regras.HorarioEnvio)
            momento = regras.ParaUtc(regras.DataLocal(agora).ToDateTime(regras.HorarioEnvio));

        var resultado = await executor.ExecutarAsync(
            OrigemExecucao.Manual, () => ((RelogioDeHomologacao)relogio).Simular(momento));
        return Ok(ResultadoAgendadorDto.De(resultado, regras, momento));
    }

    /// <summary>Últimas mensagens do modo simulado, com os links e códigos, da mais nova para a mais antiga.</summary>
    [HttpGet("emails")]
    public ActionResult<IReadOnlyList<EmailSimuladoDto>> Emails([FromQuery] string? para, [FromServices] CaixaSimulada caixa)
    {
        Segredo.Exigir(Request, Cabecalho, _configuracao.Segredo);
        return Ok(caixa.Listar(para));
    }
}

/// <summary>Tira o HomologacaoController da aplicação: a rota deixa de existir, em vez de só recusar.</summary>
public class SemHomologacao : IApplicationFeatureProvider<ControllerFeature>
{
    public void PopulateFeature(IEnumerable<ApplicationPart> partes, ControllerFeature recurso)
    {
        foreach (var tipo in recurso.Controllers.Where(c => c.AsType() == typeof(HomologacaoController)).ToList())
            recurso.Controllers.Remove(tipo);
    }
}
