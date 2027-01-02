using System.Globalization;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Middlewares;

namespace SistemaPerfumaria.API.Servicos;

public class ResumoDiarioServico : IResumoDiarioServico
{
    private const int MaximoDeTentativas = 4;
    private const int EnviosNoPainel = 7;

    /// <summary>
    /// Espera depois da primeira falha. Dobra a cada nova falha. Menor que o intervalo padrão entre ciclos
    /// (15 minutos), para a nova tentativa não perder o ciclo seguinte por segundos.
    /// </summary>
    private static readonly TimeSpan EsperaInicial = TimeSpan.FromMinutes(10);

    /// <summary>Bem acima do tempo limite do envio: depois disso, quem reservou com certeza parou.</summary>
    private static readonly TimeSpan ReservaAbandonada = TimeSpan.FromMinutes(10);

    private readonly IEnvioEmailRepositorio _envios;
    private readonly IConfiguracaoNotificacaoRepositorio _configuracoes;
    private readonly IUsuarioRepositorio _usuarios;
    private readonly IGeradorNotificacaoServico _gerador;
    private readonly IEmailServico _email;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
    private readonly IUsuarioAtual _usuarioAtual;
    private readonly FrontendConfiguracao _frontend;
    private readonly NotificacaoOptions _opcoes;
    private readonly TimeProvider _relogio;
    private readonly ILogger<ResumoDiarioServico> _logger;

    public ResumoDiarioServico(
        IEnvioEmailRepositorio envios,
        IConfiguracaoNotificacaoRepositorio configuracoes,
        IUsuarioRepositorio usuarios,
        IGeradorNotificacaoServico gerador,
        IEmailServico email,
        IUnidadeDeTrabalho unidadeDeTrabalho,
        IUsuarioAtual usuarioAtual,
        FrontendConfiguracao frontend,
        IOptions<NotificacaoOptions> opcoes,
        TimeProvider relogio,
        ILogger<ResumoDiarioServico> logger)
    {
        _envios = envios;
        _configuracoes = configuracoes;
        _usuarios = usuarios;
        _gerador = gerador;
        _email = email;
        _unidadeDeTrabalho = unidadeDeTrabalho;
        _usuarioAtual = usuarioAtual;
        _frontend = frontend;
        _opcoes = opcoes.Value;
        _relogio = relogio;
        _logger = logger;
    }

    private DateTime AgoraUtc => _relogio.GetUtcNow().UtcDateTime;

    public async Task<ResultadoEnvioEmail?> EnviarAsync(CancellationToken cancelamento = default)
    {
        var usuarioId = _usuarioAtual.Id
            ?? throw new UnauthorizedAccessException("Usuário não identificado.");
        var hoje = _opcoes.DataLocal(AgoraUtc);

        try
        {
            var envio = await _envios.ObterAsync(TipoEmail.ResumoDiario, hoje, cancelamento);
            if (envio is not null && !PodeTentarDeNovo(envio))
                return await EncerrarSeAbandonadoAsync(envio, cancelamento);

            var configuracao = await _configuracoes.ObterAsync(cancelamento) ?? new ConfiguracaoNotificacao();
            if (!configuracao.ReceberResumoEmail)
                return null;

            // A conta pode ter mudado depois que a lista de usuários foi lida.
            var usuario = await _usuarios.ObterPorIdAsync(usuarioId);
            if (usuario is not { Ativo: true, EmailVerificado: true })
                return null;

            var avisos = await _gerador.ListarAvisosAtuaisAsync(cancelamento);
            if (avisos.Count == 0)
                return null;

            // Tudo pronto antes de reservar: se a API parar até aqui, a próxima verificação recomeça.
            var mensagem = ResumoDiarioTemplate.Montar(usuario, hoje, avisos, _frontend);

            envio = await ReservarAsync(envio, hoje, cancelamento);
            if (envio is null)
                return null;

            // Daqui em diante sem cancelamento: interromper deixaria o resultado desconhecido.
            var resultado = EnderecoValido(mensagem.Para)
                ? await _email.EnviarHtmlAsync(mensagem)
                : new ResultadoEnvioEmail(StatusEnvioEmail.Falhou, Erro: "O e-mail da conta não é um endereço válido.");

            RegistrarResultado(envio, resultado);
            await _unidadeDeTrabalho.SalvarAsync(CancellationToken.None);
            RegistrarNoLog(envio, usuarioId);

            return new ResultadoEnvioEmail(envio.Status, Erro: envio.Erro);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Só o tipo do erro: a mensagem poderia trazer dados da loja.
            _logger.LogError(
                "Falha ao processar o resumo diário do usuário {UsuarioId}. Tipo da exceção: {TipoExcecao}",
                usuarioId, ex.GetType().Name);
            throw;
        }
    }

    public async Task<PainelResumoDto> ObterPainelAsync(CancellationToken cancelamento = default)
    {
        var envios = await _envios.ListarRecentesAsync(TipoEmail.ResumoDiario, EnviosNoPainel, cancelamento);
        return new PainelResumoDto(
            _opcoes.EmailHabilitado,
            _opcoes.HorarioEnvio.ToString("HH:mm", CultureInfo.InvariantCulture),
            envios.Select(e => new EnvioResumoDto(
                e.DataReferencia, e.Status, e.Tentativas, e.UltimaTentativaEm, e.ProximaTentativaEm, e.EnviadoEm, e.EntregueEm)).ToList());
    }

    private bool PodeTentarDeNovo(EnvioEmail envio) =>
        envio.Status == StatusEnvioEmail.FalhaTemporaria && envio.ProximaTentativaEm <= AgoraUtc;

    /// <summary>A API parou no meio de um envio: pode ter saído ou não, então não repete.</summary>
    private async Task<ResultadoEnvioEmail?> EncerrarSeAbandonadoAsync(EnvioEmail envio, CancellationToken cancelamento)
    {
        if (envio.Status != StatusEnvioEmail.Enviando || AgoraUtc - envio.UltimaTentativaEm < ReservaAbandonada)
            return null;

        envio.Status = StatusEnvioEmail.Incerto;
        envio.Erro = "A API foi interrompida durante o envio.";

        try
        {
            await _unidadeDeTrabalho.SalvarAsync(cancelamento);
        }
        catch (ConflitoDeDadosException)
        {
            // Outra execução já concluiu este registro.
            return null;
        }

        RegistrarNoLog(envio, envio.UsuarioId);
        return new ResultadoEnvioEmail(envio.Status, Erro: envio.Erro);
    }

    /// <summary>Grava a reserva antes de enviar. Nulo quando outra execução reservou primeiro.</summary>
    private async Task<EnvioEmail?> ReservarAsync(EnvioEmail? envio, DateOnly hoje, CancellationToken cancelamento)
    {
        if (envio is null)
        {
            envio = new EnvioEmail { Tipo = TipoEmail.ResumoDiario, DataReferencia = hoje, CriadoEm = AgoraUtc };
            _envios.Adicionar(envio);
        }

        envio.Status = StatusEnvioEmail.Enviando;
        envio.Tentativas++;
        envio.UltimaTentativaEm = AgoraUtc;
        envio.ProximaTentativaEm = null;
        envio.Erro = null;

        try
        {
            await _unidadeDeTrabalho.SalvarAsync(cancelamento);
            return envio;
        }
        catch (ConflitoDeDadosException)
        {
            return null;
        }
    }

    private void RegistrarResultado(EnvioEmail envio, ResultadoEnvioEmail resultado)
    {
        envio.Status = resultado.Status;
        envio.IdentificadorProvedor = resultado.Identificador;
        envio.Erro = resultado.Erro;

        if (resultado.Status == StatusEnvioEmail.Enviado)
            envio.EnviadoEm = AgoraUtc;

        if (resultado.Status != StatusEnvioEmail.FalhaTemporaria)
            return;

        if (envio.Tentativas >= MaximoDeTentativas)
        {
            envio.Status = StatusEnvioEmail.Falhou;
            return;
        }

        var espera = EsperaInicial * Math.Pow(2, envio.Tentativas - 1);
        envio.ProximaTentativaEm = AgoraUtc + (resultado.Aguardar > espera ? resultado.Aguardar.Value : espera);
    }

    private void RegistrarNoLog(EnvioEmail envio, int usuarioId) =>
        _logger.Log(
            envio.Status is StatusEnvioEmail.Enviado or StatusEnvioEmail.Simulado ? LogLevel.Information : LogLevel.Warning,
            "Resumo diário de {DataReferencia} do usuário {UsuarioId}: {Status}, tentativa {Tentativa}. {Erro}",
            envio.DataReferencia, usuarioId, envio.Status, envio.Tentativas, envio.Erro);

    private static bool EnderecoValido(string email) =>
        MailAddress.TryCreate(email, out var endereco) && endereco.Address == email;
}
