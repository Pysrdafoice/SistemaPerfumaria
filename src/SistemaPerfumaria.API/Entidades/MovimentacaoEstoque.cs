using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Entidades;

/// <summary>
/// Registro imutável de uma alteração no estoque. Erros são corrigidos com um novo ajuste,
/// nunca editando ou apagando a movimentação.
/// </summary>
public class MovimentacaoEstoque : EntidadeBase 
{
    public int ProdutoId { get; set; }
    public Produto Produto { get; set; } = null!;

    public TipoMovimentacaoEstoque Tipo { get; set; }

    // Sempre positiva: é o tamanho da alteração. O sentido vem de Anterior e Posterior.
    public int Quantidade { get; set; }
    public int QuantidadeAnterior { get; set; }
    public int QuantidadePosterior { get; set; }

    public string? Observacao { get; set; }

    // Preenchido quando a movimentação nasce de uma venda (saída) ou de um cancelamento (entrada).
    public int? VendaId { get; set; }
    public Venda? Venda { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
