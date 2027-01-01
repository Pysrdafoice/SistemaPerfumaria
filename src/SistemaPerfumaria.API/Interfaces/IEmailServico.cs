using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.API.Interfaces;

public interface IEmailServico
{
    /// <summary>
    /// Envia um e-mail de texto simples. Nunca lança erro por falha de envio (ela só é registrada no log),
    /// para que a resposta da API não revele se o e-mail existe. Devolve se o envio foi feito.
    /// </summary>
    Task<bool> EnviarAsync(string para, string assunto, string corpo);

    /// <summary>
    /// Envia uma mensagem em HTML pela API do Brevo, uma única vez. Não lança erro por falha de envio:
    /// o resultado diz se saiu, se vale tentar de novo ou se não há como saber.
    /// </summary>
    Task<ResultadoEnvioEmail> EnviarHtmlAsync(MensagemEmail mensagem);
}
