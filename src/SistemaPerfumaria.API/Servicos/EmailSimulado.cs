using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Servicos;

/// <summary>Modo Simulado: guarda a mensagem na memória e responde o que a configuração mandar. Não usa a rede.</summary>
public class EmailSimulado : IEmailServico
{
    private readonly StatusEnvioEmail _resultado;
    private readonly CaixaSimulada _caixa;
    private readonly TimeProvider _relogio;
    private readonly ILogger<EmailSimulado> _logger;

    public EmailSimulado(
        EmailConfiguracao configuracao, CaixaSimulada caixa, TimeProvider relogio, ILogger<EmailSimulado> logger)
    {
        _resultado = configuracao.ResultadoSimulado;
        _caixa = caixa;
        _relogio = relogio;
        _logger = logger;
    }

    public Task<bool> EnviarAsync(string para, string assunto, string corpo) =>
        Task.FromResult(Simular(para, assunto, corpo, null).Aceito);

    public Task<ResultadoEnvioEmail> EnviarHtmlAsync(MensagemEmail mensagem) =>
        Task.FromResult(Simular(mensagem.Para, mensagem.Assunto, mensagem.Texto, mensagem.Html));

    private ResultadoEnvioEmail Simular(string para, string assunto, string texto, string? html)
    {
        _caixa.Guardar(new EmailSimuladoDto(para, assunto, texto, html, _relogio.GetUtcNow().UtcDateTime, _resultado));

        // Sem destinatário nem conteúdo: o texto pode ter um link ou código válido.
        _logger.LogInformation("E-mail simulado \"{Assunto}\": {Resultado}", assunto, _resultado);

        var resultado = new ResultadoEnvioEmail(_resultado);
        return resultado.Aceito ? resultado : resultado with { Erro = "Falha simulada." };
    }
}

/// <summary>Últimas mensagens simuladas. Some quando a API reinicia.</summary>
public class CaixaSimulada
{
    private const int Capacidade = 100;
    private readonly LinkedList<EmailSimuladoDto> _mensagens = new();

    public void Guardar(EmailSimuladoDto mensagem)
    {
        lock (_mensagens)
        {
            _mensagens.AddFirst(mensagem);
            if (_mensagens.Count > Capacidade)
                _mensagens.RemoveLast();
        }
    }

    /// <summary>Da mais nova para a mais antiga.</summary>
    public IReadOnlyList<EmailSimuladoDto> Listar(string? para)
    {
        lock (_mensagens)
            return _mensagens
                .Where(m => string.IsNullOrEmpty(para) || m.Para.Equals(para, StringComparison.OrdinalIgnoreCase))
                .ToList();
    }
}
