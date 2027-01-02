using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Middlewares;
using SistemaPerfumaria.API.Regras;

namespace SistemaPerfumaria.API.Servicos;

public class VerificacaoEmailServico : IVerificacaoEmailServico
{
    public const int MinutosDeValidade = 30;
    public const int SegundosEntreEnvios = 60;
    public const int MaximoEnviosPorHora = 5;

    private readonly IUsuarioRepositorio _usuarios;
    private readonly IVerificacaoEmailRepositorio _verificacoes;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
    private readonly IEmailServico _email;
    private readonly FrontendConfiguracao _frontend;
    private readonly TimeProvider _relogio;
    private readonly ILogger<VerificacaoEmailServico> _logger;

    public VerificacaoEmailServico(
        IUsuarioRepositorio usuarios,
        IVerificacaoEmailRepositorio verificacoes,
        IUnidadeDeTrabalho unidadeDeTrabalho,
        IEmailServico email,
        FrontendConfiguracao frontend,
        TimeProvider relogio,
        ILogger<VerificacaoEmailServico> logger)
    {
        _usuarios = usuarios;
        _verificacoes = verificacoes;
        _unidadeDeTrabalho = unidadeDeTrabalho;
        _email = email;
        _frontend = frontend;
        _relogio = relogio;
        _logger = logger;
    }

    public async Task<bool> EnviarParaContaNovaAsync(Usuario usuario) =>
        await PrepararAsync(usuario) is { } mensagem && await EnviarAsync(mensagem);

    public async Task ReenviarAsync(string email)
    {
        var usuario = await _usuarios.ObterPorEmailAsync(email.Trim().ToLowerInvariant());
        if (usuario is null || !usuario.Ativo || usuario.EmailVerificado)
            return;

        // Não espera o envio: a demora revelaria que o e-mail tem conta. As falhas ficam no log.
        if (await PrepararAsync(usuario) is { } mensagem)
            _ = EnviarAsync(mensagem);
    }

    public async Task ConfirmarAsync(string token)
    {
        var verificacao = await _verificacoes.ObterPorHashAsync(CalcularHash(token));

        if (verificacao?.Usuario is not { Ativo: true } usuario)
            throw Recusa(CodigosDeErro.TokenInvalido, "Não reconhecemos este endereço. Abra de novo o link do e-mail ou peça outro.");

        if (verificacao.UsadoEm is not null)
            throw JaUtilizado();

        if (verificacao.InvalidadoEm is not null)
            throw Recusa(CodigosDeErro.TokenInvalido,
                "Este link foi substituído por um mais novo. Use o último e-mail que enviamos.");

        var agora = _relogio.GetUtcNow().UtcDateTime;
        if (verificacao.ExpiraEmUtc <= agora)
            throw Recusa(CodigosDeErro.TokenExpirado,
                $"O link vale só por {MinutosDeValidade} minutos. Peça um novo para continuar.");

        verificacao.UsadoEm = agora;
        usuario.EmailVerificado = true;
        usuario.EmailVerificadoEm = agora;

        try
        {
            await _unidadeDeTrabalho.SalvarAsync();
        }
        catch (ConflitoDeDadosException)
        {
            throw JaUtilizado();
        }
    }

    /// <summary>Grava um token novo e monta o e-mail. Nulo quando não pode enviar agora.</summary>
    private async Task<MensagemEmail?> PrepararAsync(Usuario usuario)
    {
        if (!_frontend.Valida)
        {
            _logger.LogError("A confirmação de e-mail não foi enviada: configure Frontend:BaseUrl com https://.");
            return null;
        }

        var agora = _relogio.GetUtcNow().UtcDateTime;
        var recentes = await _verificacoes.ListarDatasDesdeAsync(usuario.Id, agora.AddHours(-1));
        if (recentes.Count >= MaximoEnviosPorHora || recentes.Any(data => data > agora.AddSeconds(-SegundosEntreEnvios)))
            return null;

        // Só o link mais novo vale.
        foreach (var anterior in await _verificacoes.ListarPendentesAsync(usuario.Id))
            anterior.InvalidadoEm = agora;

        var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        _verificacoes.Adicionar(new VerificacaoEmail
        {
            UsuarioId = usuario.Id,
            TokenHash = CalcularHash(token),
            CriadoEm = agora,
            ExpiraEmUtc = agora.AddMinutes(MinutosDeValidade)
        });

        try
        {
            await _unidadeDeTrabalho.SalvarAsync();
        }
        catch (ConflitoDeDadosException)
        {
            // Outro pedido da mesma conta chegou junto e já vai enviar o link.
            return null;
        }

        // Depois do #, o token não chega ao servidor do site nem aos logs de acesso dele.
        return VerificacaoEmailTemplate.Montar(usuario, _frontend.Link($"confirmar-email#token={token}"));
    }

    /// <summary>Nunca lança erro. O log não leva destinatário, conteúdo nem token.</summary>
    private async Task<bool> EnviarAsync(MensagemEmail mensagem)
    {
        string? motivo;
        try
        {
            var resultado = await _email.EnviarHtmlAsync(mensagem);
            if (resultado.Aceito)
                return true;
            motivo = resultado.Erro;
        }
        catch (Exception erro)
        {
            motivo = erro.GetType().Name;
        }

        _logger.LogError("Falha ao enviar a confirmação de e-mail: {Motivo}", motivo);
        return false;
    }

    /// <summary>O token já tem 256 bits aleatórios, então um resumo simples basta para não revelá-lo.</summary>
    private static string CalcularHash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static ErroComCodigoException JaUtilizado() =>
        Recusa(CodigosDeErro.TokenUtilizado, "Seu e-mail já está confirmado. É só entrar.");

    private static ErroComCodigoException Recusa(string codigo, string mensagem) =>
        new(StatusCodes.Status400BadRequest, codigo, mensagem);
}
