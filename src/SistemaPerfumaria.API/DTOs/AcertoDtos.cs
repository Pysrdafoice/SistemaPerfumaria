using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.DTOs;

/// <summary>Um produto no acerto do mês: o que vendeu e o que ainda tem em estoque.</summary>
public record AcertoProdutoDto(
    int ProdutoId,
    string Nome,
    int QuantidadeVendida,
    decimal ValorVendido,
    decimal CustoVendido,
    decimal Lucro,
    int EstoqueAtual,
    decimal ValorEstoqueCusto,
    bool Parado);

/// <summary>Um boleto (pedido de compra) que aparece no acerto: faturado, pago ou ainda a pagar.</summary>
public record AcertoBoletoDto(
    int PedidoId,
    DateOnly DataFaturamento,
    DateOnly DataVencimento,
    SituacaoPedidoCompra Situacao,
    bool EmAtraso,
    DateOnly? DataPagamento,
    decimal ValorProdutos,
    decimal ValorMulta,
    decimal ValorJuros,
    decimal ValorTotal);

/// <summary>Os números do mês de uma marca. "Sem marca" (MarcaId nulo) reúne produtos sem marca.</summary>
public record AcertoMarcaDto(
    int? MarcaId,
    string Marca,
    int PedidosDoMes,
    decimal ComprasDoMes,
    decimal BoletosPagosNoMes,
    decimal MultaEJurosPagos,
    decimal TotalPagoNoMes,
    decimal VencemNoMes,
    decimal AindaAPagar,
    decimal EmAtraso,
    int QuantidadeVendida,
    decimal ValorVendido,
    decimal CustoVendido,
    decimal Lucro,
    int UnidadesEmEstoque,
    decimal ValorEstoqueCusto,
    decimal ValorEstoqueVenda,
    int ProdutosParados,
    IReadOnlyList<AcertoProdutoDto> Produtos,
    IReadOnlyList<AcertoBoletoDto> Boletos);

public record AcertoTotaisDto(
    int PedidosDoMes,
    decimal ComprasDoMes,
    decimal BoletosPagosNoMes,
    decimal MultaEJurosPagos,
    decimal TotalPagoNoMes,
    decimal VencemNoMes,
    decimal AindaAPagar,
    decimal EmAtraso,
    int QuantidadeVendida,
    decimal ValorVendido,
    decimal CustoVendido,
    decimal Lucro,
    int UnidadesEmEstoque,
    decimal ValorEstoqueCusto,
    decimal ValorEstoqueVenda,
    int ProdutosParados);

public record AcertoMensalDto(
    int Ano,
    int Mes,
    DateOnly De,
    DateOnly Ate,
    IReadOnlyList<AcertoMarcaDto> Marcas,
    AcertoTotaisDto Totais);
