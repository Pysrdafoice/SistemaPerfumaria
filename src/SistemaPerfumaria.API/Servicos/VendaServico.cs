using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Mapeamentos;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Regras;

namespace SistemaPerfumaria.API.Servicos;

public class VendaServico : IVendaServico
{
    private const int MaximoParcelas = 12;

    private sealed record ItemVendaPreparado(Produto Produto, int Quantidade);

    private readonly IVendaRepositorio _vendas;
    private readonly IProdutoRepositorio _produtos;
    private readonly IClienteRepositorio _clientes;
    private readonly IMovimentacaoEstoqueRepositorio _movimentacoes;
    private readonly IAuditoriaServico _auditoria;
    private readonly IUsuarioAtual _usuarioAtual;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public VendaServico(
        IVendaRepositorio vendas,
        IProdutoRepositorio produtos,
        IClienteRepositorio clientes,
        IMovimentacaoEstoqueRepositorio movimentacoes,
        IAuditoriaServico auditoria,
        IUsuarioAtual usuarioAtual,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _vendas = vendas;
        _produtos = produtos;
        _clientes = clientes;
        _movimentacoes = movimentacoes;
        _auditoria = auditoria;
        _usuarioAtual = usuarioAtual;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task<List<VendaResumoDto>> ListarAsync(
        int? clienteId, TipoVenda? tipo, SituacaoVenda? situacao, DateTime? de, DateTime? ate, int? limite)
    {
        var inicio = PeriodoUtc.InicioDoDia(de);
        var fimExclusivo = PeriodoUtc.FimExclusivoDoDia(ate);

        var vendas = await _vendas.ListarAsync(
            clienteId, tipo, situacao, inicio, fimExclusivo, Math.Clamp(limite ?? 100, 1, 500));

        return vendas.Select(v => v.ParaResumoDto()).ToList();
    }

    public async Task<VendaDto> ObterPorIdAsync(int id)
    {
        var venda = await ObterVendaOuFalharAsync(id);
        return venda.ParaDto(HorarioBrasil.Hoje(DateTime.UtcNow));
    }

    public async Task<ResultadoIdempotente<VendaDto>> CriarAsync(VendaCriarDto dto)
    {
        var usuarioId = ObterUsuarioId();

        if (dto.ChaveIdempotencia == Guid.Empty)
            throw new InvalidOperationException(
                "Informe a chave de idempotência (um GUID gerado para cada venda).");

        var hoje = HorarioBrasil.Hoje(DateTime.UtcNow);

        // Mesma chave: devolve a venda que já foi registrada, sem criar outra nem mexer no estoque.
        var existente = await _vendas.ObterPorChaveAsync(dto.ChaveIdempotencia);
        if (existente is not null)
            return new ResultadoIdempotente<VendaDto>(existente.ParaDto(hoje), false);

        var cliente = await ObterClienteParaVendaAsync(dto);

        var venda = new Venda
        {
            ChaveIdempotencia = dto.ChaveIdempotencia,
            Cliente = cliente,
            ClienteId = cliente?.Id,
            Tipo = dto.Tipo,
            UsuarioId = usuarioId
        };

        var itensPreparados = await ValidarItensAsync(dto);
        venda.ValorTotal = itensPreparados.Sum(i => i.Quantidade * i.Produto.PrecoVenda);

        if (venda.ValorTotal <= 0)
            throw new InvalidOperationException("O valor total da venda deve ser maior que zero.");

        if (dto.Tipo == TipoVenda.AVista)
            MontarVendaAVista(venda, dto, hoje, usuarioId);
        else
            MontarVendaFiado(venda, dto, hoje);

        BaixarEstoqueEAdicionarItens(venda, itensPreparados, usuarioId);

        // Venda, itens, parcelas, pagamento, baixa do estoque e movimentações: tudo ou nada.
        _vendas.Adicionar(venda);
        await _unidadeDeTrabalho.SalvarAsync();

        return new ResultadoIdempotente<VendaDto>(venda.ParaDto(hoje), true);
    }

    public async Task<VendaDto> CancelarAsync(int id, VendaCancelarDto dto)
    {
        var usuarioId = ObterUsuarioId();
        var venda = await ObterVendaOuFalharAsync(id);
        var motivo = dto.Motivo.Trim();

        // Lança erro se já foi cancelada ou se houve qualquer pagamento.
        venda.Cancelar(motivo, DateTime.UtcNow);

        foreach (var item in venda.Itens)
        {
            var produto = item.Produto;
            var anterior = produto.QuantidadeEstoque;
            produto.QuantidadeEstoque = anterior + item.Quantidade;

            _movimentacoes.Adicionar(new MovimentacaoEstoque
            {
                Produto = produto,
                ProdutoId = produto.Id,
                Venda = venda,
                VendaId = venda.Id,
                Tipo = TipoMovimentacaoEstoque.Entrada,
                Quantidade = item.Quantidade,
                QuantidadeAnterior = anterior,
                QuantidadePosterior = produto.QuantidadeEstoque,
                Observacao = $"Cancelamento da venda {venda.Id}",
                UsuarioId = usuarioId
            });
        }

        _auditoria.Registrar(
            AcaoAuditoria.CancelamentoVenda,
            nameof(Venda),
            venda.Id,
            $"Venda cancelada. Motivo: {motivo}");

        await _unidadeDeTrabalho.SalvarAsync();

        return venda.ParaDto(HorarioBrasil.Hoje(DateTime.UtcNow));
    }

    private async Task<Cliente?> ObterClienteParaVendaAsync(VendaCriarDto dto)
    {
        Cliente? cliente = null;

        if (dto.ClienteId.HasValue)
        {
            cliente = await _clientes.ObterPorIdAsync(dto.ClienteId.Value)
                ?? throw new InvalidOperationException("O cliente informado não existe.");

            if (!cliente.Ativo)
                throw new InvalidOperationException("O cliente informado está inativo.");
        }

        if (dto.Tipo == TipoVenda.Fiado)
        {
            if (cliente is null)
                throw new InvalidOperationException("A venda fiado exige um cliente.");

            if (cliente.Nivel == NivelCliente.Nivel3)
                throw new InvalidOperationException(
                    "Cliente de nível 3 não pode comprar fiado. A venda à vista está liberada.");
        }

        return cliente;
    }

    private async Task<List<ItemVendaPreparado>> ValidarItensAsync(VendaCriarDto dto)
    {
        // O mesmo produto repetido na lista vira um único item, com as quantidades somadas.
        var itens = dto.Itens
            .GroupBy(i => i.ProdutoId)
            .Select(g => new { ProdutoId = g.Key, Quantidade = g.Sum(i => i.Quantidade) })
            .ToList();

        var produtos = await _produtos.ObterPorIdsAsync(itens.Select(i => i.ProdutoId).ToList());
        var itensPreparados = new List<ItemVendaPreparado>(itens.Count);

        foreach (var item in itens)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == item.ProdutoId)
                ?? throw new InvalidOperationException($"O produto {item.ProdutoId} não existe.");

            if (!produto.Ativo)
                throw new InvalidOperationException($"O produto '{produto.Nome}' está inativo.");

            if (item.Quantidade > produto.QuantidadeEstoque)
                throw new InvalidOperationException(
                    $"Estoque insuficiente para '{produto.Nome}'. Disponível: {produto.QuantidadeEstoque}.");

            itensPreparados.Add(new ItemVendaPreparado(produto, item.Quantidade));
        }

        return itensPreparados;
    }

    private void BaixarEstoqueEAdicionarItens(
        Venda venda, IReadOnlyList<ItemVendaPreparado> itens, int usuarioId)
    {
        foreach (var item in itens)
        {
            var produto = item.Produto;
            var anterior = produto.QuantidadeEstoque;
            produto.QuantidadeEstoque = anterior - item.Quantidade;

            venda.Itens.Add(new ItemVenda
            {
                Produto = produto,
                ProdutoId = produto.Id,
                Quantidade = item.Quantidade,
                PrecoUnitario = produto.PrecoVenda,
                CustoUnitario = produto.PrecoCusto
            });

            _movimentacoes.Adicionar(new MovimentacaoEstoque
            {
                Produto = produto,
                ProdutoId = produto.Id,
                Venda = venda,
                Tipo = TipoMovimentacaoEstoque.Saida,
                Quantidade = item.Quantidade,
                QuantidadeAnterior = anterior,
                QuantidadePosterior = produto.QuantidadeEstoque,
                Observacao = "Venda",
                UsuarioId = usuarioId
            });
        }
    }

    // Venda à vista: uma parcela única, vencida hoje e já paga, com o pagamento registrado na hora.
    private static void MontarVendaAVista(Venda venda, VendaCriarDto dto, DateOnly hoje, int usuarioId)
    {
        if (dto.FormaPagamento is null)
            throw new InvalidOperationException("Informe a forma de pagamento da venda à vista.");

        var parcela = new Parcela
        {
            Numero = 1,
            Valor = venda.ValorTotal,
            ValorPago = venda.ValorTotal,
            DataVencimento = hoje,
            Situacao = SituacaoParcela.Paga
        };

        parcela.Pagamentos.Add(new Pagamento
        {
            Valor = venda.ValorTotal,
            Forma = dto.FormaPagamento.Value,
            DataPagamento = hoje,
            UsuarioId = usuarioId
        });

        venda.Parcelas.Add(parcela);
        venda.Situacao = SituacaoVenda.Paga;
    }

    // Venda fiado: parcelas mensais, a partir da data do primeiro vencimento.
    private static void MontarVendaFiado(Venda venda, VendaCriarDto dto, DateOnly hoje)
    {
        var quantidade = dto.QuantidadeParcelas
            ?? throw new InvalidOperationException("Informe a quantidade de parcelas da venda fiado.");

        if (quantidade < 1 || quantidade > MaximoParcelas)
            throw new InvalidOperationException($"A quantidade de parcelas deve estar entre 1 e {MaximoParcelas}.");

        var primeiroVencimento = dto.DataPrimeiroVencimento
            ?? throw new InvalidOperationException("Informe a data do primeiro vencimento.");

        if (primeiroVencimento < hoje)
            throw new InvalidOperationException("O primeiro vencimento não pode ser anterior a hoje.");

        var valores = DividirEmParcelas(venda.ValorTotal, quantidade);

        if (valores.Any(v => v <= 0))
            throw new InvalidOperationException("O valor da venda é pequeno demais para essa quantidade de parcelas.");

        for (var i = 0; i < quantidade; i++)
        {
            venda.Parcelas.Add(new Parcela
            {
                Numero = i + 1,
                Valor = valores[i],
                // A partir da data original, para um vencimento dia 31 não "escorregar" para o dia 28.
                DataVencimento = primeiroVencimento.AddMonths(i)
            });
        }

        venda.Situacao = SituacaoVenda.EmAberto;
    }

    // Parcelas iguais, arredondadas para baixo no centavo. A última absorve a diferença.
    private static List<decimal> DividirEmParcelas(decimal total, int quantidade)
    {
        var valorBase = Math.Floor(total / quantidade * 100m) / 100m;
        var valores = Enumerable.Repeat(valorBase, quantidade).ToList();
        valores[quantidade - 1] = total - valorBase * (quantidade - 1);

        return valores;
    }

    private int ObterUsuarioId() =>
        _usuarioAtual.Id ?? throw new InvalidOperationException("Usuário não identificado.");

    private async Task<Venda> ObterVendaOuFalharAsync(int id) =>
        await _vendas.ObterPorIdAsync(id)
        ?? throw new InvalidOperationException($"Venda {id} não encontrada.");
}
