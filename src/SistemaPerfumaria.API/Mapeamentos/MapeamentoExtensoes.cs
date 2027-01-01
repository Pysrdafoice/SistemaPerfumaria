using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public static class MapeamentoExtensoes
{
    public static NotificacaoDto ParaDto(this Notificacao notificacao) =>
        new(notificacao.Id, notificacao.Titulo, notificacao.Mensagem, notificacao.Tipo, notificacao.Prioridade,
            notificacao.Lida, notificacao.CriadoEm, notificacao.DataLeitura, notificacao.ReferenciaId,
            notificacao.ModuloOrigem, notificacao.Resolvida, notificacao.DataResolucao);

    public static ConfiguracaoNotificacaoDto ParaDto(this ConfiguracaoNotificacao c) =>
        new(c.NotificarBoletos, c.DiasAntecedenciaBoletos, c.NotificarBoletosVencidos,
            c.NotificarContasReceber, c.DiasAntecedenciaContasReceber, c.NotificarPagamentosAtrasados,
            c.NotificarEstoqueBaixo, c.NotificarProdutosEsgotados, c.NotificarAniversarios, c.ReceberResumoEmail,
            c.AtualizadoEm);

    /// <summary>Supõe o DTO já validado: nenhum campo nulo.</summary>
    public static ConfiguracaoNotificacao ParaEntidade(this ConfiguracaoNotificacaoAtualizarDto dto) => new()
    {
        NotificarBoletos = dto.NotificarBoletos!.Value,
        DiasAntecedenciaBoletos = dto.DiasAntecedenciaBoletos!.Value,
        NotificarBoletosVencidos = dto.NotificarBoletosVencidos!.Value,
        NotificarContasReceber = dto.NotificarContasReceber!.Value,
        DiasAntecedenciaContasReceber = dto.DiasAntecedenciaContasReceber!.Value,
        NotificarPagamentosAtrasados = dto.NotificarPagamentosAtrasados!.Value,
        NotificarEstoqueBaixo = dto.NotificarEstoqueBaixo!.Value,
        NotificarProdutosEsgotados = dto.NotificarProdutosEsgotados!.Value,
        NotificarAniversarios = dto.NotificarAniversarios!.Value,
        ReceberResumoEmail = dto.ReceberResumoEmail!.Value
    };

    public static CategoriaDto ParaDto(this Categoria categoria) =>
        new(categoria.Id, categoria.Nome, categoria.Ativa);

    public static ProdutoDto ParaDto(this Produto produto) =>
        new(produto.Id, produto.Nome, produto.Descricao, produto.CodigoCatalogo,
            produto.CategoriaId, produto.Categoria?.Nome, produto.MarcaId, produto.Marca?.Nome,
            produto.Medida, produto.Unidade, produto.PrecoCusto, produto.PrecoVenda,
            produto.QuantidadeEstoque, Produto.EstoqueMinimo, produto.QuantidadeDesejadaEstoque, produto.Ativo,
            produto.CriadoEm, produto.ImagemAtualizadaEm?.Ticks);

    public static ClienteDto ParaDto(this Cliente cliente) =>
        new(cliente.Id, cliente.Nome, cliente.Telefone, cliente.Email, cliente.Nivel, cliente.Ativo,
            cliente.DataCadastro, cliente.Observacao, cliente.DataNascimento);

    public static PedidoCompraDto ParaDto(this PedidoCompra pedido, DateOnly hoje)
    {
        var minimo = pedido.Marca?.PedidoMinimoPontos;

        return new PedidoCompraDto(
            pedido.Id, pedido.MarcaId, pedido.Marca?.Nome ?? string.Empty,
            pedido.DataFaturamento, pedido.Modalidade, pedido.PercentualDesconto,
            pedido.Pontos, minimo,
            minimo.HasValue && pedido.Pontos.HasValue && pedido.Pontos.Value < minimo.Value,
            pedido.DataVencimento, pedido.Situacao, pedido.EstaEmAtraso(hoje), pedido.DataPagamento,
            pedido.ValorProdutos, pedido.ValorMulta, pedido.ValorJuros, pedido.ValorTotal,
            pedido.Observacao,
            pedido.Itens
                .Select(i => new ItemPedidoCompraDto(
                    i.ProdutoId, i.Produto?.Nome ?? string.Empty, i.Quantidade,
                    i.PrecoRevista, i.CustoUnitario, i.Subtotal))
                .ToList(),
            pedido.CriadoEm);
    }

    public static MarcaDto ParaDto(this Marca marca) =>
        new(marca.Id, marca.Nome, marca.Ativa,
            marca.PercentualDesconto, marca.PrazoPagamentoDias, marca.PedidoMinimoPontos,
            marca.ImagemAtualizadaEm?.Ticks);

    public static MovimentacaoEstoqueDto ParaDto(this MovimentacaoEstoque movimentacao, string? nomeUsuario = null) =>
        new(movimentacao.Id, movimentacao.ProdutoId, movimentacao.Produto?.Nome ?? string.Empty,
            movimentacao.Tipo, movimentacao.Quantidade, movimentacao.QuantidadeAnterior,
            movimentacao.QuantidadePosterior, movimentacao.Observacao, movimentacao.UsuarioId,
            nomeUsuario ?? movimentacao.Usuario?.Nome ?? string.Empty, movimentacao.CriadoEm, movimentacao.VendaId);

    public static AlertaEstoqueDto ParaAlertaDto(this Produto produto) =>
        new(produto.Id, produto.Nome, produto.Marca?.Nome, produto.Categoria?.Nome,
            produto.QuantidadeEstoque, Produto.EstoqueMinimo, produto.QuantidadeDesejadaEstoque,
            Math.Max(0, produto.QuantidadeDesejadaEstoque - produto.QuantidadeEstoque));

    public static PagamentoDto ParaDto(this Pagamento pagamento) =>
        new(pagamento.Id, pagamento.ParcelaId, pagamento.Valor, pagamento.Forma,
            pagamento.DataPagamento, pagamento.UsuarioId, pagamento.CriadoEm);

    public static ContaReceberDto ParaContaReceberDto(this Parcela parcela, DateOnly hoje) =>
        new(parcela.Id, parcela.VendaId, parcela.Venda?.ClienteId, parcela.Venda?.Cliente?.Nome,
            parcela.Numero, parcela.Valor, parcela.ValorPago, parcela.Saldo,
            parcela.DataVencimento, parcela.Situacao, parcela.EstaEmAtraso(hoje),
            Math.Max(0, hoje.DayNumber - parcela.DataVencimento.DayNumber));

    public static ParcelaDto ParaDto(this Parcela parcela, DateOnly hoje) =>
        new(parcela.Id, parcela.VendaId, parcela.Numero, parcela.Valor, parcela.ValorPago, parcela.Saldo,
            parcela.DataVencimento, parcela.Situacao, parcela.EstaEmAtraso(hoje),
            parcela.Pagamentos.Select(p => p.ParaDto()).ToList());

    public static VendaDto ParaDto(this Venda venda) =>
        venda.ParaDto(DateOnly.FromDateTime(DateTime.UtcNow));

    public static VendaDto ParaDto(this Venda venda, DateOnly hoje) =>
        new(venda.Id, venda.CriadoEm, venda.ClienteId, venda.Cliente?.Nome, venda.Tipo, venda.Situacao,
            venda.ValorTotal, venda.ValorRecebido, venda.ValorEmAberto, venda.CanceladaEm,
            venda.MotivoCancelamento,
            venda.Itens.Select(i => new ItemVendaDto(i.ProdutoId, i.Produto?.Nome ?? string.Empty, i.Quantidade, i.PrecoUnitario, i.Subtotal)).ToList(),
            venda.Parcelas.Select(p => p.ParaDto(hoje)).ToList());

    public static VendaResumoDto ParaResumoDto(this Venda venda) =>
        new(venda.Id, venda.CriadoEm, venda.ClienteId, venda.Cliente?.Nome, venda.Tipo, venda.Situacao,
            venda.ValorTotal, venda.ValorRecebido, venda.ValorEmAberto);

    public static RegistroAuditoriaDto ParaDto(this RegistroAuditoria registro) =>
        new(registro.Id, registro.CriadoEm, registro.UsuarioId, registro.Usuario?.Nome,
            registro.Acao, registro.Entidade, registro.EntidadeId, registro.Descricao);
}
