using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Regras;

namespace SistemaPerfumaria.API.Servicos;

public class AcertoServico : IAcertoServico
{
    private readonly IAcertoRepositorio _repositorio;

    public AcertoServico(IAcertoRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    private sealed record Vendido(int Quantidade, decimal Valor, decimal Custo);

    private sealed record Grupo(int? MarcaId, string Nome, bool Ativa);

    public async Task<AcertoMensalDto> ObterMensalAsync(int? ano, int? mes)
    {
        var hoje = HorarioBrasil.Hoje(DateTime.UtcNow);
        var anoEscolhido = ano ?? hoje.Year;
        var mesEscolhido = mes ?? hoje.Month;

        if (anoEscolhido < 2000 || anoEscolhido > 2100)
            throw new InvalidOperationException("Informe um ano entre 2000 e 2100.");

        if (mesEscolhido < 1 || mesEscolhido > 12)
            throw new InvalidOperationException("Informe um mês de 1 a 12.");

        var inicio = new DateOnly(anoEscolhido, mesEscolhido, 1);
        var fim = inicio.AddMonths(1).AddDays(-1);

        var marcas = await _repositorio.ListarMarcasAsync();
        var produtos = await _repositorio.ListarProdutosAsync();
        var itens = await _repositorio.ListarItensVendidosAsync(
            HorarioBrasil.InicioDoDiaUtc(inicio),
            HorarioBrasil.InicioDoDiaUtc(fim.AddDays(1)));
        var pedidos = await _repositorio.ListarPedidosAsync(inicio, fim);

        var vendidoPorProduto = itens
            .GroupBy(i => i.ProdutoId)
            .ToDictionary(
                g => g.Key,
                g => new Vendido(
                    g.Sum(i => i.Quantidade),
                    g.Sum(i => i.Quantidade * i.PrecoUnitario),
                    g.Sum(i => i.Quantidade * i.CustoUnitario)));

        var grupos = marcas
            .Select(m => new Grupo(m.Id, m.Nome, m.Ativa))
            .Append(new Grupo(null, "Sem marca", false))
            .ToList();

        var resultado = new List<AcertoMarcaDto>();
        foreach (var grupo in grupos)
        {
            var dto = MontarMarca(grupo, produtos, vendidoPorProduto, pedidos, inicio, fim, hoje);
            if (grupo.Ativa || dto.Produtos.Count > 0 || dto.Boletos.Count > 0)
                resultado.Add(dto);
        }

        return new AcertoMensalDto(
            anoEscolhido, mesEscolhido, inicio, fim, resultado, SomarTotais(resultado));
    }

    private static AcertoMarcaDto MontarMarca(
        Grupo grupo,
        IReadOnlyList<AcertoProdutoBase> produtos,
        Dictionary<int, Vendido> vendidoPorProduto,
        IReadOnlyList<PedidoCompra> pedidos,
        DateOnly inicio,
        DateOnly fim,
        DateOnly hoje)
    {
        var linhas = new List<AcertoProdutoDto>();
        foreach (var produto in produtos.Where(p => p.MarcaId == grupo.MarcaId))
        {
            vendidoPorProduto.TryGetValue(produto.Id, out var vendido);
            var quantidade = vendido?.Quantidade ?? 0;
            var valor = vendido?.Valor ?? 0m;
            var custo = vendido?.Custo ?? 0m;

            if (quantidade == 0 && produto.QuantidadeEstoque == 0)
                continue;

            linhas.Add(new AcertoProdutoDto(
                produto.Id,
                produto.Nome,
                quantidade,
                valor,
                custo,
                valor - custo,
                produto.QuantidadeEstoque,
                produto.QuantidadeEstoque * produto.PrecoCusto,
                produto.QuantidadeEstoque > 0 && quantidade == 0));
        }

        linhas = linhas
            .OrderByDescending(l => l.ValorVendido)
            .ThenBy(l => l.Nome)
            .ToList();

        var doGrupo = grupo.MarcaId is null
            ? new List<PedidoCompra>()
            : pedidos.Where(p => p.MarcaId == grupo.MarcaId).ToList();

        bool NoMes(DateOnly data) => data >= inicio && data <= fim;
        bool NaoPago(PedidoCompra p) => p.Situacao == SituacaoPedidoCompra.AguardandoPagamento;

        var faturadosNoMes = doGrupo.Where(p => NoMes(p.DataFaturamento)).ToList();
        var pagosNoMes = doGrupo
            .Where(p => p.Situacao == SituacaoPedidoCompra.Pago
                        && p.DataPagamento.HasValue
                        && NoMes(p.DataPagamento.Value))
            .ToList();
        var abertos = doGrupo.Where(NaoPago).ToList();

        var boletos = doGrupo
            .Where(p => NaoPago(p) || NoMes(p.DataFaturamento)
                        || (p.DataPagamento.HasValue && NoMes(p.DataPagamento.Value)))
            .OrderBy(p => p.DataVencimento)
            .ThenBy(p => p.Id)
            .Select(p => new AcertoBoletoDto(
                p.Id,
                p.DataFaturamento,
                p.DataVencimento,
                p.Situacao,
                p.EstaEmAtraso(hoje),
                p.DataPagamento,
                p.ValorProdutos,
                p.ValorMulta,
                p.ValorJuros,
                p.ValorTotal))
            .ToList();

        var valorVendido = linhas.Sum(l => l.ValorVendido);
        var custoVendido = linhas.Sum(l => l.CustoVendido);

        return new AcertoMarcaDto(
            grupo.MarcaId,
            grupo.Nome,
            faturadosNoMes.Count,
            faturadosNoMes.Sum(p => p.ValorProdutos),
            pagosNoMes.Sum(p => p.ValorProdutos),
            pagosNoMes.Sum(p => p.ValorMulta + p.ValorJuros),
            pagosNoMes.Sum(p => p.ValorTotal),
            abertos.Where(p => NoMes(p.DataVencimento)).Sum(p => p.ValorProdutos),
            abertos.Sum(p => p.ValorProdutos),
            abertos.Where(p => p.EstaEmAtraso(hoje)).Sum(p => p.ValorProdutos),
            linhas.Sum(l => l.QuantidadeVendida),
            valorVendido,
            custoVendido,
            valorVendido - custoVendido,
            linhas.Sum(l => l.EstoqueAtual),
            linhas.Sum(l => l.ValorEstoqueCusto),
            ValorEstoqueNaVenda(grupo, produtos),
            linhas.Count(l => l.Parado),
            linhas,
            boletos);
    }

    private static decimal ValorEstoqueNaVenda(Grupo grupo, IReadOnlyList<AcertoProdutoBase> produtos) =>
        produtos
            .Where(p => p.MarcaId == grupo.MarcaId)
            .Sum(p => p.QuantidadeEstoque * p.PrecoVenda);

    private static AcertoTotaisDto SomarTotais(IReadOnlyList<AcertoMarcaDto> marcas) =>
        new(
            marcas.Sum(m => m.PedidosDoMes),
            marcas.Sum(m => m.ComprasDoMes),
            marcas.Sum(m => m.BoletosPagosNoMes),
            marcas.Sum(m => m.MultaEJurosPagos),
            marcas.Sum(m => m.TotalPagoNoMes),
            marcas.Sum(m => m.VencemNoMes),
            marcas.Sum(m => m.AindaAPagar),
            marcas.Sum(m => m.EmAtraso),
            marcas.Sum(m => m.QuantidadeVendida),
            marcas.Sum(m => m.ValorVendido),
            marcas.Sum(m => m.CustoVendido),
            marcas.Sum(m => m.Lucro),
            marcas.Sum(m => m.UnidadesEmEstoque),
            marcas.Sum(m => m.ValorEstoqueCusto),
            marcas.Sum(m => m.ValorEstoqueVenda),
            marcas.Sum(m => m.ProdutosParados));
}
