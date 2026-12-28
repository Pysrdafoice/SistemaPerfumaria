using System.Globalization;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Mapeamentos;
using SistemaPerfumaria.API.Regras;

namespace SistemaPerfumaria.API.Servicos;

public class PedidoCompraServico : IPedidoCompraServico
{
    private readonly IPedidoCompraRepositorio _pedidos;
    private readonly IMarcaRepositorio _marcas;
    private readonly IProdutoRepositorio _produtos;
    private readonly IMovimentacaoEstoqueRepositorio _movimentacoes;
    private readonly IAuditoriaServico _auditoria;
    private readonly IUsuarioAtual _usuarioAtual;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public PedidoCompraServico(
        IPedidoCompraRepositorio pedidos,
        IMarcaRepositorio marcas,
        IProdutoRepositorio produtos,
        IMovimentacaoEstoqueRepositorio movimentacoes,
        IAuditoriaServico auditoria,
        IUsuarioAtual usuarioAtual,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _pedidos = pedidos;
        _marcas = marcas;
        _produtos = produtos;
        _movimentacoes = movimentacoes;
        _auditoria = auditoria;
        _usuarioAtual = usuarioAtual;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task<IReadOnlyList<PedidoCompraDto>> ListarAsync(
        int? marcaId, FiltroPedidoCompra filtro, int? limite)
    {
        var hoje = HorarioBrasil.Hoje(DateTime.UtcNow);
        var pedidos = await _pedidos.ListarAsync(marcaId, filtro, hoje, Math.Clamp(limite ?? 100, 1, 500));

        return pedidos.Select(p => p.ParaDto(hoje)).ToList();
    }

    public async Task<PedidoCompraDto> ObterPorIdAsync(int id)
    {
        var pedido = await ObterOuFalharAsync(id);
        return pedido.ParaDto(HorarioBrasil.Hoje(DateTime.UtcNow));
    }

    // Um pedido grava tudo junto: o pedido, os itens, a entrada no estoque e (no pré-pago) a despesa.
    // Ou salva tudo, ou nada.
    public async Task<PedidoCompraDto> CriarAsync(PedidoCompraCriarDto dto)
    {
        var usuarioId = _usuarioAtual.Id
            ?? throw new UnauthorizedAccessException("Usuário não identificado.");
        var hoje = HorarioBrasil.Hoje(DateTime.UtcNow);

        var marca = await _marcas.ObterPorIdAsync(dto.MarcaId)
            ?? throw new InvalidOperationException("A marca informada não existe.");

        if (!marca.Ativa)
            throw new InvalidOperationException("A marca está inativa. Ative-a para fazer pedidos.");

        var desconto = dto.PercentualDesconto ?? marca.PercentualDesconto
            ?? throw new InvalidOperationException(
                "A marca não tem desconto de revendedora cadastrado. Informe o desconto deste pedido.");

        var dataFaturamento = dto.DataFaturamento ?? hoje;
        if (dataFaturamento > hoje)
            throw new InvalidOperationException("A data de faturamento não pode ser futura.");

        var dataVencimento = ResolverVencimento(dto, marca, dataFaturamento);

        var produtos = await CarregarProdutosDoPedidoAsync(dto, marca);

        var pedido = new PedidoCompra
        {
            Marca = marca,
            MarcaId = marca.Id,
            DataFaturamento = dataFaturamento,
            Modalidade = dto.Modalidade,
            PercentualDesconto = Math.Round(desconto, 2),
            Pontos = dto.Pontos,
            DataVencimento = dataVencimento,
            Observacao = string.IsNullOrWhiteSpace(dto.Observacao) ? null : dto.Observacao.Trim(),
            UsuarioId = usuarioId
        };

        foreach (var linha in dto.Itens)
        {
            var produto = produtos[linha.ProdutoId];
            var custo = CalcularCusto(linha.PrecoRevista, pedido.PercentualDesconto);

            pedido.Itens.Add(new ItemPedidoCompra
            {
                Produto = produto,
                ProdutoId = produto.Id,
                Quantidade = linha.Quantidade,
                PrecoRevista = linha.PrecoRevista,
                CustoUnitario = custo
            });

            DarEntradaNoEstoque(produto, linha.Quantidade, custo, marca, dataFaturamento, usuarioId);
        }

        if (dto.Modalidade == ModalidadePagamentoCompra.PrePago)
            MarcarComoPago(pedido, dataFaturamento, 0m, 0m, usuarioId);

        _pedidos.Adicionar(pedido);
        await _unidadeDeTrabalho.SalvarAsync();

        return pedido.ParaDto(hoje);
    }

    public async Task<PedidoCompraDto> PagarAsync(int id, PagarPedidoCompraDto dto)
    {
        var usuarioId = _usuarioAtual.Id
            ?? throw new UnauthorizedAccessException("Usuário não identificado.");
        var hoje = HorarioBrasil.Hoje(DateTime.UtcNow);

        var pedido = await ObterOuFalharAsync(id);

        if (pedido.Situacao == SituacaoPedidoCompra.Pago)
            throw new InvalidOperationException("Este pedido já está pago.");

        var dataPagamento = dto.DataPagamento ?? hoje;

        if (dataPagamento > hoje)
            throw new InvalidOperationException("A data do pagamento não pode ser futura.");

        if (dataPagamento < pedido.DataFaturamento)
            throw new InvalidOperationException("O pagamento não pode ser anterior ao faturamento do pedido.");

        var multa = Math.Round(dto.ValorMulta, 2);
        var juros = Math.Round(dto.ValorJuros, 2);

        MarcarComoPago(pedido, dataPagamento, multa, juros, usuarioId);

        _auditoria.Registrar(
            AcaoAuditoria.PagamentoPedidoCompra,
            nameof(PedidoCompra),
            pedido.Id,
            $"Boleto do pedido de {pedido.Marca.Nome} pago em {Data(dataPagamento)}: " +
            $"produtos {Valor(pedido.ValorProdutos)}, multa {Valor(multa)}, juros {Valor(juros)}.");

        await _unidadeDeTrabalho.SalvarAsync();

        return pedido.ParaDto(hoje);
    }

    // ----- regras

    private static DateOnly ResolverVencimento(
        PedidoCompraCriarDto dto, Marca marca, DateOnly dataFaturamento)
    {
        // No pré-pago o pagamento acontece na hora do pedido: o vencimento é o próprio dia.
        if (dto.Modalidade == ModalidadePagamentoCompra.PrePago)
            return dataFaturamento;

        var vencimento = dto.DataVencimento
            ?? (marca.PrazoPagamentoDias.HasValue
                ? dataFaturamento.AddDays(marca.PrazoPagamentoDias.Value)
                : (DateOnly?)null)
            ?? throw new InvalidOperationException(
                "Informe o vencimento do boleto: a marca não tem prazo de pagamento cadastrado.");

        if (vencimento < dataFaturamento)
            throw new InvalidOperationException("O vencimento não pode ser anterior ao faturamento.");

        return vencimento;
    }

    private async Task<Dictionary<int, Produto>> CarregarProdutosDoPedidoAsync(
        PedidoCompraCriarDto dto, Marca marca)
    {
        var ids = dto.Itens.Select(i => i.ProdutoId).ToList();

        if (ids.Distinct().Count() != ids.Count)
            throw new InvalidOperationException(
                "O mesmo produto aparece mais de uma vez no pedido. Some as quantidades em uma linha só.");

        var produtos = (await _produtos.ObterPorIdsAsync(ids)).ToDictionary(p => p.Id);

        foreach (var linha in dto.Itens)
        {
            if (!produtos.TryGetValue(linha.ProdutoId, out var produto))
                throw new InvalidOperationException($"Produto {linha.ProdutoId} não encontrado.");

            if (!produto.Ativo)
                throw new InvalidOperationException($"O produto '{produto.Nome}' está inativo.");

            if (produto.MarcaId != marca.Id)
                throw new InvalidOperationException(
                    $"O produto '{produto.Nome}' não pertence à marca {marca.Nome}. " +
                    "Cada pedido é de uma marca só.");
        }

        return produtos;
    }

    /// <summary>Preço de revista menos o desconto, arredondado para o centavo.</summary>
    private static decimal CalcularCusto(decimal precoRevista, decimal percentualDesconto) =>
        Math.Round(precoRevista * (100m - percentualDesconto) / 100m, 2, MidpointRounding.AwayFromZero);

    private void DarEntradaNoEstoque(
        Produto produto, int quantidade, decimal custoUnitario,
        Marca marca, DateOnly dataFaturamento, int usuarioId)
    {
        var anterior = produto.QuantidadeEstoque;

        if ((long)anterior + quantidade > int.MaxValue)
            throw new InvalidOperationException(
                $"A quantidade do produto '{produto.Nome}' ultrapassa o limite do estoque.");

        produto.QuantidadeEstoque = anterior + quantidade;

        _movimentacoes.Adicionar(new MovimentacaoEstoque
        {
            Produto = produto,
            Tipo = TipoMovimentacaoEstoque.Entrada,
            Quantidade = quantidade,
            QuantidadeAnterior = anterior,
            QuantidadePosterior = anterior + quantidade,
            Observacao = $"Pedido de compra de {marca.Nome}, faturado em {Data(dataFaturamento)}.",
            UsuarioId = usuarioId
        });

        // O custo cadastrado do produto acompanha a compra mais recente.
        if (produto.PrecoCusto != custoUnitario)
        {
            _auditoria.Registrar(
                AcaoAuditoria.AlteracaoPreco,
                nameof(Produto),
                produto.Id,
                $"Preço alterado pelo pedido de compra: custo de {Valor(produto.PrecoCusto)} para {Valor(custoUnitario)}.");

            produto.PrecoCusto = custoUnitario;
        }
    }

    private static void MarcarComoPago(
        PedidoCompra pedido, DateOnly dataPagamento, decimal multa, decimal juros, int usuarioId)
    {
        pedido.Situacao = SituacaoPedidoCompra.Pago;
        pedido.DataPagamento = dataPagamento;
        pedido.ValorMulta = multa;
        pedido.ValorJuros = juros;

        var descricao = $"Compra {pedido.Marca.Nome}, faturada em {Data(pedido.DataFaturamento)}";

        pedido.Despesa = new Despesa
        {
            Descricao = descricao.Length > 200 ? descricao[..200] : descricao,
            Valor = pedido.ValorTotal,
            DataDespesa = dataPagamento,
            Observacao = multa > 0 || juros > 0
                ? $"Produtos {Valor(pedido.ValorProdutos)}, multa {Valor(multa)}, juros {Valor(juros)}."
                : null,
            UsuarioId = usuarioId
        };
    }

    private async Task<PedidoCompra> ObterOuFalharAsync(int id) =>
        await _pedidos.ObterPorIdAsync(id)
        ?? throw new InvalidOperationException($"Pedido de compra {id} não encontrado.");

    private static string Valor(decimal valor) => valor.ToString("0.00", CultureInfo.InvariantCulture);

    private static string Data(DateOnly data) => data.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
}
