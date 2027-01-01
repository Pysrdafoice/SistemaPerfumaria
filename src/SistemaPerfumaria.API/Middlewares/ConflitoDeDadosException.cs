namespace SistemaPerfumaria.API.Middlewares;

/// <summary>
/// Outra operação gravou ao mesmo tempo. Continua sendo uma InvalidOperationException, então a API
/// responde como antes; o tipo próprio só permite que um serviço decida tentar de novo.
/// </summary>
public class ConflitoDeDadosException : InvalidOperationException
{
    public ConflitoDeDadosException(string mensagem) : base(mensagem)
    {
    }
}
