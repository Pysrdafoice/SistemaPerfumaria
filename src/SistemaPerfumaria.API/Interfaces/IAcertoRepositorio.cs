using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public record AcertoMarcaBase(int Id, string Nome, bool Ativa);

public record AcertoProdutoBase(
    int Id,
    string Nome,
    int? MarcaId,
    decimal PrecoCusto,
    decimal PrecoVenda,
    int QuantidadeEstoque);

public record AcertoItemVendido(int ProdutoId, int Quantidade, decimal PrecoUnitario, decimal CustoUnitario);

public interface IAcertoRepositorio
{
    Task<IReadOnlyList<AcertoMarcaBase>> ListarMarcasAsync();

    /// <summary>Todos os produtos, inclusive os desativados: um produto vendido no mês entra no acerto mesmo assim.</summary>
    Task<IReadOnlyList<AcertoProdutoBase>> ListarProdutosAsync();

    /// <summary>Itens de vendas não canceladas criadas entre dois instantes UTC.</summary>
    Task<IReadOnlyList<AcertoItemVendido>> ListarItensVendidosAsync(DateTime deUtc, DateTime ateExclusivoUtc);

    /// <summary>
    /// Pedidos de compra que importam para o mês: faturados no mês, pagos no mês ou ainda a pagar.
    /// Vem com os itens, para somar o valor dos produtos.
    /// </summary>
    Task<IReadOnlyList<PedidoCompra>> ListarPedidosAsync(DateOnly de, DateOnly ate);
}
