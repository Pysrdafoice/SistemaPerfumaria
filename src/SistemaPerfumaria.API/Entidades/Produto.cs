using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Entidades;

public class Produto : EntidadeDeUsuarioBase
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }

    public string? CodigoCatalogo { get; set; }

    // Conteúdo do produto (ex.: 100 ml, 500 g). Os dois campos são opcionais e andam juntos.
    public decimal? Medida { get; set; }
    public UnidadeMedida? Unidade { get; set; }

    public int? CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    public int? MarcaId { get; set; }
    public Marca? Marca { get; set; }

    public decimal PrecoCusto { get; set; }
    public decimal PrecoVenda { get; set; }

    public int QuantidadeEstoque { get; set; }

    /// <summary>
    /// Limite do alerta de estoque baixo. É fixo e automático: não é mais cadastrado por produto.
    /// </summary>
    public const int EstoqueMinimo = 1;

    public int QuantidadeDesejadaEstoque { get; set; }

    public bool Ativo { get; set; } = true;

    /// <summary>Quando a foto foi enviada pela última vez. Nulo: o produto não tem foto.</summary>
    public DateTime? ImagemAtualizadaEm { get; set; }

    public bool EstoqueBaixo => QuantidadeEstoque <= EstoqueMinimo;
}
