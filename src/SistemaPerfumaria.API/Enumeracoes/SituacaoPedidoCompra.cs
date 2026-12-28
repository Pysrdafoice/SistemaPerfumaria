namespace SistemaPerfumaria.API.Enumeracoes;

/// <summary>"Atrasado" não é uma situação gravada: é calculado pela data de vencimento.</summary>
public enum SituacaoPedidoCompra
{
    AguardandoPagamento = 1,
    Pago = 2
}

public enum FiltroPedidoCompra
{
    Todos = 0,
    Pendentes = 1,
    Atrasados = 2,
    Pagos = 3
}
