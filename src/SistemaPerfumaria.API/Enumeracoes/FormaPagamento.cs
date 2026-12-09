namespace SistemaPerfumaria.API.Enumeracoes;

/// <summary>Apenas identifica como o dinheiro foi recebido. Não há integração com meios de pagamento.</summary>
public enum FormaPagamento
{
    Dinheiro = 1,
    Pix = 2,
    CartaoDebito = 3,
    CartaoCredito = 4
}
