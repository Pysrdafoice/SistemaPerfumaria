using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Entidades;

/// <summary>Dinheiro recebido. Nunca é editado nem apagado: não existe estorno.</summary>
public class Pagamento : EntidadeBase
{
    public int ParcelaId { get; set; }
    public Parcela Parcela { get; set; } = null!;

    public decimal Valor { get; set; }
    public FormaPagamento Forma { get; set; }
    public DateOnly DataPagamento { get; set; }

    // Preenchida nos pagamentos registrados manualmente. A venda à vista gera o pagamento sem chave.
    public Guid? ChaveIdempotencia { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
