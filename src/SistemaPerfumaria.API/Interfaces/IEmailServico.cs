namespace SistemaPerfumaria.API.Interfaces;

public interface IEmailServico
{
    /// <summary>
    /// Envia um e-mail de texto simples. Nunca lança erro por falha de envio (ela só é registrada no log),
    /// para que a resposta da API não revele se o e-mail existe. Devolve se o envio foi feito.
    /// </summary>
    Task<bool> EnviarAsync(string para, string assunto, string corpo);
}
