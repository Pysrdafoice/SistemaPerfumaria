namespace SistemaPerfumaria.Dominio.Excecoes;

/// <summary>Credenciais inválidas ou acesso negado (HTTP 401).</summary>
public class ExcecaoNaoAutorizada : Exception
{
    public ExcecaoNaoAutorizada(string mensagem) : base(mensagem)
    {
    }
}
