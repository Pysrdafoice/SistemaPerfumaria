using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface IVerificacaoEmailServico
{
    /// <summary>
    /// Envia o link de confirmação para uma conta já gravada. Falha de envio não lança erro:
    /// devolve falso, e a pessoa pode pedir o reenvio.
    /// </summary>
    Task<bool> EnviarParaContaNovaAsync(Usuario usuario);

    /// <summary>
    /// Envia um link novo e invalida o anterior. Não informa se o e-mail existe, se já foi confirmado
    /// ou se o limite de envios foi atingido.
    /// </summary>
    Task ReenviarAsync(string email);

    /// <summary>Confirma o e-mail da conta dona do token. Não inicia sessão.</summary>
    Task ConfirmarAsync(string token);
}
