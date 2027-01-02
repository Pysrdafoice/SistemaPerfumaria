namespace SistemaPerfumaria.API.Middlewares;

/// <summary>Regra de negócio que o site precisa reconhecer. O código vai no campo "codigo" da resposta.</summary>
public class ErroComCodigoException : InvalidOperationException
{
    public int Status { get; }
    public string Codigo { get; }

    public ErroComCodigoException(int status, string codigo, string mensagem) : base(mensagem)
    {
        Status = status;
        Codigo = codigo;
    }
}
