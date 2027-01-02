using Microsoft.Extensions.Options;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Mapeamentos;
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

    public async Task<ResultadoResumos> EnviarResumosAsync(
        OrigemExecucao origem = OrigemExecucao.Automatica, CancellationToken cancelamento = default)
    {
        var inicio = _relogio.GetUtcNow().UtcDateTime;
        var execucao = new ExecucaoResumo
        {
            Origem = origem, InicioEm = inicio, CriadoEm = inicio, DataReferencia = _opcoes.DataLocal(inicio)
        };
        var motivos = new Dictionary<string, int>();

        try
        {
            if (MotivoParaNaoEnviar(inicio) is { } motivo)
                motivos[motivo] = 1;
            else
                await EnviarParaTodosAsync(execucao, motivos, cancelamento);
        }
        catch (Exception ex)
        {
            motivos[$"Interrompida ({ex.GetType().Name})."] = 1;
            throw;
        }
        finally
        {
            // A verificação automática roda o dia todo: só interessa quando tentou enviar.
            if (origem != OrigemExecucao.Automatica || execucao.Enviados + execucao.Simulados + execucao.Falhas > 0)
                await RegistrarAsync(execucao, motivos);
        }

        return new ResultadoResumos(execucao.Enviados, execucao.Falhas, execucao.Simulados, execucao.Ignorados);
    }

    private async Task EnviarParaTodosAsync(
        ExecucaoResumo execucao, Dictionary<string, int> motivos, CancellationToken cancelamento)
    {
        foreach (var usuarioId in await _usuarios.ListarIdsAtivosAsync(cancelamento))
        {
            ResultadoEnvioEmail? resultado;
            try
            {
                resultado = await ComoUsuarioAsync<IResumoDiarioServico, ResultadoEnvioEmail?>(
                    usuarioId, resumo => resumo.EnviarAsync(cancelamento), cancelamento);
            }
            catch (Exception ex) when (!cancelamento.IsCancellationRequested)
            {
                // O serviço já registrou o erro. A falha de uma conta não impede as outras.
                resultado = new ResultadoEnvioEmail(StatusEnvioEmail.Falhou, Erro: $"Erro interno ({ex.GetType().Name}).");
            }

            execucao.Usuarios++;
            switch (resultado?.Status)
            {
                case StatusEnvioEmail.Enviado: execucao.Enviados++; break;
                case StatusEnvioEmail.Simulado: execucao.Simulados++; break;
                case StatusEnvioEmail.Ignorado or null: execucao.Ignorados++; break;
                default: execucao.Falhas++; break;
            }

            if (resultado?.Erro is { } erro)
                motivos[erro] = motivos.GetValueOrDefault(erro) + 1;

            // O problema é do provedor (limite, chave, rede) e valeria para todos: o resto fica para o próximo ciclo.
            if (resultado?.Status == StatusEnvioEmail.FalhaTemporaria)
                break;
        }
    }

    private string? MotivoParaNaoEnviar(DateTime agoraUtc)
    {
        if (!_opcoes.EmailHabilitado)
            return "O envio de resumos está desligado.";

        if (_opcoes.HoraLocal(agoraUtc) < _opcoes.HorarioEnvio)
            return "Antes do horário de envio.";

        if (_email.PodeEnviarHtml && _frontend.Valida)
            return null;

        _logger.LogWarning(
            "Resumo diário ligado, mas não enviado: confira Email:ChaveApiBrevo, Email:Remetente e Frontend:BaseUrl");
        return "Configuração de e-mail ou do endereço do site incompleta.";
    }

    /// <summary>Guarda a execução para consulta. Se não conseguir, os envios já feitos continuam valendo.</summary>
    private async Task RegistrarAsync(ExecucaoResumo execucao, Dictionary<string, int> motivos)
    {
        execucao.FimEm = _relogio.GetUtcNow().UtcDateTime;
        if (motivos.Count > 0)
        {
            var texto = string.Join(" ", motivos.Select(m => m.Value > 1 ? $"{m.Key} ({m.Value} vezes)" : m.Key));
            execucao.Motivos = texto.Length > ExecucaoResumoConfiguracao.TamanhoMotivos
                ? texto[..ExecucaoResumoConfiguracao.TamanhoMotivos]
                : texto;
        }

        try
        {
            await using var escopo = _escopos.CreateAsyncScope();
            escopo.ServiceProvider.GetRequiredService<IExecucaoResumoRepositorio>().Adicionar(execucao);
            await escopo.ServiceProvider.GetRequiredService<IUnidadeDeTrabalho>().SalvarAsync(CancellationToken.None);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                "A execução do resumo diário não foi registrada. Tipo da exceção: {TipoExcecao}", ex.GetType().Name);
        }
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
