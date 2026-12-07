namespace SistemaPerfumaria.Dominio.Excecoes;

/// <summary>Operação conflita com dados existentes, como nome duplicado (HTTP 409).</summary>
public class ExcecaoConflito : Exception
{
    public ExcecaoConflito(string mensagem) : base(mensagem)
    {
    }
}
