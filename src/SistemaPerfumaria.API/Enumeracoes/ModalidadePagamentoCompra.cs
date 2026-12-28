namespace SistemaPerfumaria.API.Enumeracoes;

/// <summary>Como a revendedora paga o pedido feito à marca.</summary>
public enum ModalidadePagamentoCompra
{
    /// <summary>Recebe os produtos e paga depois, por boleto com vencimento (crédito aprovado).</summary>
    PosPago = 1,

    /// <summary>Paga na hora do pedido (Pix, boleto à vista ou cartão) e só depois recebe.</summary>
    PrePago = 2
}
