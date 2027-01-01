using Microsoft.Extensions.Options;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Regras;

namespace SistemaPerfumaria.API.Servicos;

public class ProcessadorNotificacaoServico : IProcessadorNotificacaoServico
{
    private readonly IUsuarioRepositorio _usuarios;
    private readonly IServiceScopeFactory _escopos;
    private readonly NotificacaoOptions _opcoes;
    private readonly EmailConfiguracao _email;
    private readonly FrontendConfiguracao _frontend;
    private readonly TimeProvider _relogio;
    private readonly ILogger<ProcessadorNotificacaoServico> _logger;

    public ProcessadorNotificacaoServico(
        IUsuarioRepositorio usuarios,
        IServiceScopeFactory escopos,
        IOptions<NotificacaoOptions> opcoes,
        EmailConfiguracao email,
        FrontendConfiguracao frontend,
        TimeProvider relogio,
        ILogger<ProcessadorNotificacaoServico> logger)
    {
        _usuarios = usuarios;
        _escopos = escopos;
        _opcoes = opcoes.Value;
        _email = email;
        _frontend = frontend;
        _relogio = relogio;
        _logger = logger;
    }

    public async Task<ResultadoProcessamento> ProcessarTodosAsync(CancellationToken cancelamento = default)
    {
        var usuarios = await _usuarios.ListarIdsAtivosAsync(cancelamento);
        int falhas = 0, criadas = 0, atualizadas = 0, resolvidas = 0, ignoradas = 0;

        // Uma conta por vez, para não ocupar as conexões usadas pelas requisições.
        foreach (var usuarioId in usuarios)
        {
            try
            {
                var resultado = await ComoUsuarioAsync<IGeradorNotificacaoServico, ResultadoSincronizacao>(
                    usuarioId, gerador => gerador.GerarTodasAsync(cancelamento), cancelamento);
                criadas += resultado.Criadas;
                atualizadas += resultado.Atualizadas;
                resolvidas += resultado.Resolvidas;
                ignoradas += resultado.Ignoradas;
            }
            catch (Exception) when (!cancelamento.IsCancellationRequested)
            {
                // O gerador já registrou o erro. A falha de uma conta não impede as outras.
                falhas++;
            }
        }

        return new ResultadoProcessamento(usuarios.Count, falhas, criadas, atualizadas, resolvidas, ignoradas);
    }

    public async Task<ResultadoResumos> EnviarResumosAsync(CancellationToken cancelamento = default)
    {
        int enviados = 0, naoEnviados = 0;

        if (!_opcoes.EmailHabilitado
            || HorarioBrasil.HoraLocal(_relogio.GetUtcNow().UtcDateTime) < _opcoes.HorarioEnvio
            || !ConfiguracaoCompleta())
            return new ResultadoResumos(enviados, naoEnviados);

        foreach (var usuarioId in await _usuarios.ListarIdsAtivosAsync(cancelamento))
        {
            StatusEnvioEmail? status;
            try
            {
                status = await ComoUsuarioAsync<IResumoDiarioServico, StatusEnvioEmail?>(
                    usuarioId, resumo => resumo.EnviarAsync(cancelamento), cancelamento);
            }
            catch (Exception) when (!cancelamento.IsCancellationRequested)
            {
                // O serviço já registrou o erro. A falha de uma conta não impede as outras.
                naoEnviados++;
                continue;
            }

            if (status == StatusEnvioEmail.Enviado)
                enviados++;
            else if (status is not null)
                naoEnviados++;

            // O problema é do provedor (limite, chave, rede) e valeria para todos: o resto fica para o próximo ciclo.
            if (status == StatusEnvioEmail.FalhaTemporaria)
                break;
        }

        return new ResultadoResumos(enviados, naoEnviados);
    }

    private bool ConfiguracaoCompleta()
    {
        if (_email is { UsaBrevo: true, Configurado: true } && _frontend.Valida)
            return true;

        _logger.LogWarning(
            "Resumo diário ligado, mas não enviado: confira Email:ChaveApiBrevo, Email:Remetente e Frontend:BaseUrl");
        return false;
    }

    /// <summary>Cada conta tem escopo, DbContext e identidade próprios: nada passa de uma para a outra.</summary>
    private async Task<TResultado> ComoUsuarioAsync<TServico, TResultado>(
        int usuarioId, Func<TServico, Task<TResultado>> acao, CancellationToken cancelamento)
        where TServico : notnull
    {
        cancelamento.ThrowIfCancellationRequested();

        await using var escopo = _escopos.CreateAsyncScope();
        escopo.ServiceProvider.GetRequiredService<UsuarioAtual>().AssumirSemRequisicao(usuarioId);
        return await acao(escopo.ServiceProvider.GetRequiredService<TServico>());
    }
}
