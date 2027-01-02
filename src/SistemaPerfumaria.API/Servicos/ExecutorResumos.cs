using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Servicos;

/// <summary>
/// Roda o envio dos resumos a pedido de uma requisição. Uma requisição não pode agir em nome de uma conta sem o
/// login dela (ver UsuarioAtual), por isso o envio roda sem o contexto HTTP, como no serviço em segundo plano.
/// Só para se a API encerrar: quem chamou pode desistir de esperar sem interromper os envios.
/// </summary>
public class ExecutorResumos
{
    private readonly IServiceScopeFactory _escopos;
    private readonly IHostApplicationLifetime _aplicacao;

    public ExecutorResumos(IServiceScopeFactory escopos, IHostApplicationLifetime aplicacao)
    {
        _escopos = escopos;
        _aplicacao = aplicacao;
    }

    /// <param name="origem">Quem pediu.</param>
    /// <param name="antes">Preparação que vale só para esta execução, como simular um horário.</param>
    public Task<ResultadoResumos> ExecutarAsync(OrigemExecucao origem, Action? antes = null)
    {
        using (ExecutionContext.SuppressFlow())
            return Task.Run(async () =>
            {
                antes?.Invoke();
                await using var escopo = _escopos.CreateAsyncScope();
                return await escopo.ServiceProvider
                    .GetRequiredService<IProcessadorNotificacaoServico>()
                    .EnviarResumosAsync(origem, _aplicacao.ApplicationStopping);
            });
    }
}
