using System.Globalization;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Middlewares;

namespace SistemaPerfumaria.API.Entidades;

public class Parcela : EntidadeDeUsuarioBase 
{
    public int VendaId { get; set; }
    public Venda Venda { get; set; } = null!;

    public int Numero { get; set; }
    public decimal Valor { get; set; }
    public decimal ValorPago { get; set; }
    public DateOnly DataVencimento { get; set; }
    public SituacaoParcela Situacao { get; set; } = SituacaoParcela.Pendente;

    public ICollection<Pagamento> Pagamentos { get; set; } = new List<Pagamento>();

    public decimal Saldo => Situacao == SituacaoParcela.Cancelada ? 0m : Valor - ValorPago;

    public bool EstaEmAtraso(DateOnly hoje) =>
        (Situacao == SituacaoParcela.Pendente || Situacao == SituacaoParcela.ParcialmentePaga)
        && DataVencimento < hoje;

    /// <summary>Atualiza o valor pago e a situação. Não aceita valor maior que o saldo.</summary>
    public void RegistrarPagamento(decimal valor)
    {
        if (Situacao == SituacaoParcela.Cancelada)
            throw new InvalidOperationException("Parcela cancelada não aceita pagamento.");

        if (Situacao == SituacaoParcela.Paga)
            throw new InvalidOperationException("Esta parcela já está paga.");

        if (valor <= 0)
            throw new InvalidOperationException("O valor do pagamento deve ser maior que zero.");

        if (valor > Saldo)
            throw new InvalidOperationException(
                "Pagamento acima do saldo da parcela. Saldo: " +
                Saldo.ToString("0.00", CultureInfo.InvariantCulture) + ".");

        ValorPago += valor;
        Situacao = ValorPago >= Valor ? SituacaoParcela.Paga : SituacaoParcela.ParcialmentePaga;
    }

    public void Cancelar()
    {
        Situacao = SituacaoParcela.Cancelada;
    }
}
