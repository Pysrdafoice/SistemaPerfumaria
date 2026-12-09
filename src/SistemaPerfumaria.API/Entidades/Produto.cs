using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Entidades;

public class Produto
{
    public int Id { get; set; }
    // Alerta de estoque: avisa quando resta esta quantidade ou menos.
    public const int LimiteEstoqueBaixo = 1;

    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }

    public string? CodigoInterno { get; set; }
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
    public int EstoqueMinimo { get; set; }
    public int QuantidadeDesejadaEstoque { get; set; }

    public bool Ativo { get; set; } = true;

    public bool EstoqueBaixo => QuantidadeEstoque <= LimiteEstoqueBaixo;
}
