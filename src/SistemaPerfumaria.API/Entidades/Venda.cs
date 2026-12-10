using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Entidades;

public class Venda : EntidadeBase
{
    // GUID gerado pelo cliente (Angular) para cada venda. Evita registrar a mesma venda duas vezes.
    public Guid ChaveIdempotencia { get; set; }


    public int? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public TipoVenda Tipo { get; set; }
    public SituacaoVenda Situacao { get; set; } = SituacaoVenda.EmAberto;

    // Soma dos itens. Não existe desconto.
    public decimal ValorTotal { get; set; }

    public DateTime? CanceladaEm { get; set; }
    public string? MotivoCancelamento { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public ICollection<ItemVenda> Itens { get; set; } = new List<ItemVenda>();
    public ICollection<Parcela> Parcelas { get; set; } = new List<Parcela>();

    // Faturamento é somente o valor recebido.
    public decimal ValorRecebido => Parcelas.Sum(p => p.ValorPago);

    public decimal ValorEmAberto =>
        Situacao == SituacaoVenda.Cancelada ? 0m : ValorTotal - ValorRecebido;

    public void AtualizarSituacao()
    {
        if (Situacao == SituacaoVenda.Cancelada)
            return;

        Situacao = Parcelas.All(p => p.Situacao == SituacaoParcela.Paga)
            ? SituacaoVenda.Paga
            : SituacaoVenda.EmAberto;
    }

    /// <summary>
    /// Só é possível cancelar se não houve pagamento. Não existe estorno de pagamento.
    /// </summary>
    public void Cancelar(string motivo, DateTime agoraUtc)
    {
        if (Situacao == SituacaoVenda.Cancelada)
            throw new InvalidOperationException("A venda já está cancelada.");

        if (Parcelas.Any(p => p.ValorPago > 0))
            throw new InvalidOperationException(
                "Venda com pagamento registrado não pode ser cancelada. Não há estorno de pagamento.");

        foreach (var parcela in Parcelas)
            parcela.Cancelar();

        Situacao = SituacaoVenda.Cancelada;
        MotivoCancelamento = motivo;
        CanceladaEm = agoraUtc;
    }
}
