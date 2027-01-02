using Microsoft.Extensions.Options;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.BackgroundServices;

/// <summary>
/// Agenda a verificação das notificações e o envio dos resumos: uma vez ao iniciar e outra a cada intervalo.
/// O ciclo é adiantado para cair no horário do resumo diário.
/// Só roda enquanto o processo da API está ativo. Se a hospedagem suspender a API, a verificação da
/// próxima inicialização encontra o que venceu no intervalo, porque as regras olham a situação atual.
/// </summary>
public class NotificacaoBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _escopos;
    private readonly NotificacaoOptions _opcoes;
    private readonly TimeProvider _relogio;
    private readonly ILogger<NotificacaoBackgroundService> _logger;

    public NotificacaoBackgroundService(
        IServiceScopeFactory escopos,
        IOptions<NotificacaoOptions> opcoes,
        TimeProvider relogio,
        ILogger<NotificacaoBackgroundService> logger)
    {
        _escopos = escopos;
        _opcoes = opcoes.Value;
        _relogio = relogio;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken encerramento)
    {
        if (!_opcoes.Habilitado)
        {
            _logger.LogInformation("Verificação automática de notificações desabilitada na configuração");
            return;
        }

        // Devolve o controle antes do primeiro ciclo, para não segurar a inicialização da API.
        await Task.Yield();

        _logger.LogInformation(
            "Verificação automática de notificações iniciada, a cada {IntervaloMinutos} minutos",
            _opcoes.IntervaloMinutos);

        using var temporizador = new PeriodicTimer(TimeSpan.FromMinutes(_opcoes.IntervaloMinutos), _relogio);

        try
        {
            // O próximo ciclo só começa depois que o anterior termina: não há ciclos sobrepostos.
            do
            {
                await ExecutarCicloAsync(encerramento);
                await EnviarResumosAsync(encerramento);

                var espera = ProximaEspera();
                if (temporizador.Period != espera)
                    temporizador.Period = espera;
            }
            while (await temporizador.WaitForNextTickAsync(encerramento));
        }
        catch (Exception) when (encerramento.IsCancellationRequested)
        {
            _logger.LogInformation("Verificação automática de notificações encerrada junto com a API");
        }
    }

    /// <summary>O intervalo normal, ou menos se o horário do resumo diário chegar antes.</summary>
    private TimeSpan ProximaEspera()
    {
        var intervalo = TimeSpan.FromMinutes(_opcoes.IntervaloMinutos);
        if (!_opcoes.EmailHabilitado)
            return intervalo;

        // Um segundo a mais, para o temporizador não disparar antes do horário.
        var agora = _relogio.GetUtcNow().UtcDateTime;
        var ateOResumo = _opcoes.ProximoEnvioUtc(agora) - agora + TimeSpan.FromSeconds(1);
        return ateOResumo < intervalo ? ateOResumo : intervalo;
    }

    private async Task ExecutarCicloAsync(CancellationToken encerramento)
    {
        var inicio = _relogio.GetTimestamp();
        _logger.LogInformation("Ciclo de notificações iniciado");

        try
        {
            await using var escopo = _escopos.CreateAsyncScope();
            var resultado = await escopo.ServiceProvider
                .GetRequiredService<IProcessadorNotificacaoServico>()
                .ProcessarTodosAsync(encerramento);

            _logger.LogInformation(
                "Ciclo de notificações concluído em {DuracaoMs} ms: {Usuarios} usuários, {Falhas} falhas, " +
                "{Criadas} criadas, {Atualizadas} atualizadas, {Resolvidas} resolvidas, {Ignoradas} ignoradas",
                DuracaoMs(inicio), resultado.Usuarios, resultado.Falhas,
                resultado.Criadas, resultado.Atualizadas, resultado.Resolvidas, resultado.Ignoradas);
        }
        catch (Exception ex) when (!encerramento.IsCancellationRequested)
        {
            // Só o tipo do erro: a mensagem poderia trazer dados da loja ou da conexão.
            _logger.LogError(
                "Ciclo de notificações falhou em {DuracaoMs} ms. Tipo da exceção: {TipoExcecao}. " +
                "A próxima tentativa será no próximo intervalo",
                DuracaoMs(inicio), ex.GetType().Name);
        }
    }

    /// <summary>Separado da geração: um não depende do sucesso do outro.</summary>
    private async Task EnviarResumosAsync(CancellationToken encerramento)
    {
        try
        {
            await using var escopo = _escopos.CreateAsyncScope();
            var resultado = await escopo.ServiceProvider
                .GetRequiredService<IProcessadorNotificacaoServico>()
                .EnviarResumosAsync(OrigemExecucao.Automatica, encerramento);

            if (resultado.Enviados + resultado.NaoEnviados + resultado.Simulados > 0)
                _logger.LogInformation(
                    "Resumos diários: {Enviados} enviados, {Simulados} simulados, {NaoEnviados} não enviados",
                    resultado.Enviados, resultado.Simulados, resultado.NaoEnviados);
        }
        catch (Exception ex) when (!encerramento.IsCancellationRequested)
        {
            _logger.LogError(
                "O envio dos resumos diários falhou. Tipo da exceção: {TipoExcecao}", ex.GetType().Name);
        }
    }

    private long DuracaoMs(long inicio) => (long)_relogio.GetElapsedTime(inicio).TotalMilliseconds;
}
