using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Servicos;

/// <summary>Modo Homologacao: passa adiante só as mensagens para endereços da lista autorizada.</summary>
public class EmailHomologacao : IEmailServico
{
    private readonly IEmailServico _real;
    private readonly string[] _autorizados;
    private readonly ILogger<EmailHomologacao> _logger;

    public EmailHomologacao(IEmailServico real, EmailConfiguracao configuracao, ILogger<EmailHomologacao> logger)
    {
        _real = real;
        _autorizados = configuracao.DestinatariosAutorizados;
        _logger = logger;
    }

    public async Task<bool> EnviarAsync(string para, string assunto, string corpo) =>
        Autorizado(para, assunto) && await _real.EnviarAsync(para, assunto, corpo);

    public async Task<ResultadoEnvioEmail> EnviarHtmlAsync(MensagemEmail mensagem) =>
        Autorizado(mensagem.Para, mensagem.Assunto)
            ? await _real.EnviarHtmlAsync(mensagem)
            : new ResultadoEnvioEmail(StatusEnvioEmail.Ignorado, Erro: "Destinatário fora da lista autorizada.");

    private bool Autorizado(string para, string assunto)
    {
        if (_autorizados.Contains(para, StringComparer.OrdinalIgnoreCase))
            return true;

        _logger.LogWarning("E-mail \"{Assunto}\" bloqueado: destinatário fora da lista autorizada", assunto);
        return false;
    }
}
