namespace SistemaPerfumaria.Dominio.Excecoes;

/// <summary>Dados válidos no formato, mas que violam uma regra de negócio (HTTP 400).</summary>
public class ExcecaoRegraDeNegocio : Exception
{
    public ExcecaoRegraDeNegocio(string mensagem) : base(mensagem)
    {
    }
}
