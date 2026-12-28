namespace SistemaPerfumaria.API.Interfaces;

public record ClienteComprasBase(int ClienteId, string Nome, int QuantidadeCompras, decimal ValorComprado, DateTime UltimaCompraUtc);

public record ItemVendidoGrupo(string? Categoria, string? Marca, int Quantidade, decimal Valor);

public interface IPainelRepositorio
{
    /// <summary>Compras por cliente em vendas não canceladas. Datas nulas: sem limite.</summary>
    Task<IReadOnlyList<ClienteComprasBase>> ListarComprasPorClienteAsync(DateTime? deUtc, DateTime? ateExclusivoUtc);

    /// <summary>Itens de vendas não canceladas com a categoria e a marca atuais do produto.</summary>
    Task<IReadOnlyList<ItemVendidoGrupo>> ListarItensVendidosPorGrupoAsync(DateTime? deUtc, DateTime? ateExclusivoUtc);
}
