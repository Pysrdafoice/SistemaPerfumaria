namespace SistemaPerfumaria.API.DTOs;

/// <summary>Cliente no ranking de quem mais compra (vendas não canceladas).</summary>
public record RankingClienteDto(
    int ClienteId,
    string Nome,
    int QuantidadeCompras,
    decimal ValorComprado,
    DateOnly UltimaCompra);

/// <summary>Uma fatia da pizza: uma categoria ou uma marca.</summary>
public record FatiaVendasDto(string Nome, decimal Valor, int Quantidade);

public record VendasPorGrupoDto(
    decimal TotalVendido,
    IReadOnlyList<FatiaVendasDto> Categorias,
    IReadOnlyList<FatiaVendasDto> Marcas);
