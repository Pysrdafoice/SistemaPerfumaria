namespace SistemaPerfumaria.Dominio.Excecoes;

/// <summary>Registro solicitado não existe (HTTP 404).</summary>
public class ExcecaoNaoEncontrada : Exception
{
    public ExcecaoNaoEncontrada(string mensagem) : base(mensagem)
    {
    }
}
