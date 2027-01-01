using System.Net;
using System.Net.Http.Json;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Mapeamentos;

namespace SistemaPerfumaria.API.Servicos;

public class EmailSmtpServico : IEmailServico
{
    private static readonly JsonSerializerOptions SemNulos = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _http;
    private readonly EmailConfiguracao _configuracao;
    private readonly IHostEnvironment _ambiente;
    private readonly ILogger<EmailSmtpServico> _logger;

    public EmailSmtpServico(
        HttpClient http,
        EmailConfiguracao configuracao,
        IHostEnvironment ambiente,
        ILogger<EmailSmtpServico> logger)
    {
        _http = http;
        _configuracao = configuracao;
        _ambiente = ambiente;
        _logger = logger;
    }

    private async Task<HttpResponseMessage> PostarNoBrevoAsync(
        string para, string assunto, string texto, string? html = null)
    {
        using var pedido = new HttpRequestMessage(HttpMethod.Post, "https://api.brevo.com/v3/smtp/email")
        {
            Content = JsonContent.Create(new
            {
                sender = new { email = _configuracao.Remetente, name = _configuracao.NomeRemetente },
                to = new[] { new { email = para } },
                subject = assunto,
                textContent = texto,
                htmlContent = html
            }, options: SemNulos)
        };
        pedido.Headers.Add("api-key", _configuracao.ChaveApiBrevo);

        return await _http.SendAsync(pedido);
    }

    private async Task EnviarPeloBrevoAsync(string para, string assunto, string corpo)
    {
        using var resposta = await PostarNoBrevoAsync(para, assunto, corpo);
        if (!resposta.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"Brevo recusou o envio ({(int)resposta.StatusCode}): {await resposta.Content.ReadAsStringAsync()}");
    }

    public async Task<ResultadoEnvioEmail> EnviarHtmlAsync(MensagemEmail mensagem)
    {
        if (!_configuracao.UsaBrevo || !_configuracao.Configurado)
            return new ResultadoEnvioEmail(StatusEnvioEmail.Falhou, Erro: "O envio pelo Brevo não está configurado.");

        try
        {
            using var resposta = await PostarNoBrevoAsync(
                mensagem.Para, mensagem.Assunto, mensagem.Texto, mensagem.Html);
            return await InterpretarAsync(resposta);
        }
        catch (HttpRequestException erro) when (erro.HttpRequestError
            is HttpRequestError.NameResolutionError
            or HttpRequestError.ConnectionError
            or HttpRequestError.SecureConnectionError)
        {
            return new ResultadoEnvioEmail(
                StatusEnvioEmail.FalhaTemporaria, Erro: $"Sem conexão com o Brevo ({erro.HttpRequestError}).");
        }
        catch (Exception erro) when (erro is HttpRequestException or OperationCanceledException)
        {
            // A conexão abriu, mas a resposta não chegou: o Brevo pode ter aceitado.
            return new ResultadoEnvioEmail(StatusEnvioEmail.Incerto, Erro: "O Brevo não respondeu a tempo.");
        }
    }

    private static async Task<ResultadoEnvioEmail> InterpretarAsync(HttpResponseMessage resposta)
    {
        var corpo = await LerCorpoAsync(resposta);

        if (resposta.IsSuccessStatusCode)
            return new ResultadoEnvioEmail(
                StatusEnvioEmail.Enviado, Campo(corpo, "messageId", EnvioEmailConfiguracao.TamanhoIdentificador));

        // Só o código: a mensagem do Brevo pode trazer o endereço do destinatário ou o IP do servidor.
        var codigo = Campo(corpo, "code", 80);
        var erro = $"O Brevo respondeu {(int)resposta.StatusCode}{(codigo is null ? "" : $" ({codigo})")}.";
        var semCreditos = codigo?.Contains("credits", StringComparison.OrdinalIgnoreCase) == true;

        var status = resposta.StatusCode switch
        {
            // Recusas que dependem da conta ou do momento, não da mensagem: chave, IP, créditos, limite.
            HttpStatusCode.Unauthorized or HttpStatusCode.PaymentRequired or HttpStatusCode.Forbidden
                or HttpStatusCode.TooManyRequests or HttpStatusCode.ServiceUnavailable => StatusEnvioEmail.FalhaTemporaria,
            _ when semCreditos => StatusEnvioEmail.FalhaTemporaria,
            >= HttpStatusCode.InternalServerError => StatusEnvioEmail.Incerto,
            _ => StatusEnvioEmail.Falhou
        };

        return new ResultadoEnvioEmail(status, Erro: erro, Aguardar: EsperaPedida(resposta));
    }

    private static TimeSpan? EsperaPedida(HttpResponseMessage resposta) =>
        resposta.StatusCode == HttpStatusCode.TooManyRequests
        && resposta.Headers.TryGetValues("x-sib-ratelimit-reset", out var valores)
        && int.TryParse(valores.FirstOrDefault(), out var segundos) && segundos > 0
            ? TimeSpan.FromSeconds(segundos)
            : null;

    /// <summary>Uma resposta ilegível não muda o que o código de status já disse.</summary>
    private static async Task<JsonElement?> LerCorpoAsync(HttpResponseMessage resposta)
    {
        try
        {
            return await resposta.Content.ReadFromJsonAsync<JsonElement>();
        }
        catch (Exception erro) when (erro is JsonException or HttpRequestException or IOException or OperationCanceledException)
        {
            return null;
        }
    }

    private static string? Campo(JsonElement? corpo, string nome, int maximo)
    {
        if (corpo is not { ValueKind: JsonValueKind.Object } json
            || !json.TryGetProperty(nome, out var valor)
            || valor.ValueKind != JsonValueKind.String)
            return null;

        var texto = valor.GetString()!;
        return texto.Length > maximo ? texto[..maximo] : texto;
    }

    public async Task<bool> EnviarAsync(string para, string assunto, string corpo)
    {
        if (!_configuracao.Configurado)
        {
            _logger.LogWarning(
                "Envio de e-mail não configurado (seção Email). A mensagem \"{Assunto}\" não foi enviada.",
                assunto);

            // Só no desenvolvimento: mostra o conteúdo no log para testar sem servidor de e-mail.
            if (_ambiente.IsDevelopment())
                _logger.LogInformation("E-mail para {Para} (somente desenvolvimento):\n{Corpo}", para, corpo);

            return false;
        }

        try
        {
            if (_configuracao.UsaBrevo)
            {
                await EnviarPeloBrevoAsync(para, assunto, corpo);
                return true;
            }

            using var mensagem = new MailMessage
            {
                From = new MailAddress(_configuracao.Remetente, _configuracao.NomeRemetente, Encoding.UTF8),
                Subject = assunto,
                SubjectEncoding = Encoding.UTF8,
                Body = corpo,
                BodyEncoding = Encoding.UTF8,
                IsBodyHtml = false
            };
            mensagem.To.Add(new MailAddress(para));

            using var cliente = new SmtpClient(_configuracao.Host, _configuracao.Porta)
            {
                EnableSsl = _configuracao.UsarSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Timeout = 15_000
            };

            if (!string.IsNullOrWhiteSpace(_configuracao.Usuario))
                cliente.Credentials = new NetworkCredential(_configuracao.Usuario, _configuracao.Senha);

            await cliente.SendMailAsync(mensagem);
            return true;
        }
        catch (Exception erro)
        {
            // Não relança: a resposta ao usuário precisa ser igual com ou sem falha de envio.
            _logger.LogError(erro, "Falha ao enviar e-mail \"{Assunto}\".", assunto);
            return false;
        }
    }
}
