using System.Net;
using System.Net.Http.Json;
using System.Net.Mail;
using System.Text;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Servicos;

public class EmailSmtpServico : IEmailServico
{
    private readonly EmailConfiguracao _configuracao;
    private readonly IHostEnvironment _ambiente;
    private readonly ILogger<EmailSmtpServico> _logger;

    public EmailSmtpServico(
        EmailConfiguracao configuracao,
        IHostEnvironment ambiente,
        ILogger<EmailSmtpServico> logger)
    {
        _configuracao = configuracao;
        _ambiente = ambiente;
        _logger = logger;
    }

    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };

    private async Task EnviarPeloBrevoAsync(string para, string assunto, string corpo)
    {
        using var pedido = new HttpRequestMessage(HttpMethod.Post, "https://api.brevo.com/v3/smtp/email")
        {
            Content = JsonContent.Create(new
            {
                sender = new { email = _configuracao.Remetente, name = _configuracao.NomeRemetente },
                to = new[] { new { email = para } },
                subject = assunto,
                textContent = corpo
            })
        };
        pedido.Headers.Add("api-key", _configuracao.ChaveApiBrevo);

        using var resposta = await Http.SendAsync(pedido);
        if (!resposta.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"Brevo recusou o envio ({(int)resposta.StatusCode}): {await resposta.Content.ReadAsStringAsync()}");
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
