using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public static class MapeamentoExtensoes
{
    public static CategoriaDto ParaDto(this Categoria categoria) =>
        new(categoria.Id, categoria.Nome, categoria.Ativa);

    public static ProdutoDto ParaDto(this Produto produto) =>
        new(produto.Id, produto.Nome, produto.Descricao, produto.CodigoInterno, produto.CodigoCatalogo,
            produto.CategoriaId, produto.Categoria?.Nome, produto.MarcaId, produto.Marca?.Nome,
            produto.Medida, produto.Unidade, produto.PrecoCusto, produto.PrecoVenda,
            produto.QuantidadeEstoque, produto.EstoqueMinimo, produto.QuantidadeDesejadaEstoque, produto.Ativo);

    public static ClienteDto ParaDto(this Cliente cliente) =>
        new(cliente.Id, cliente.Nome, cliente.Telefone, cliente.Email, cliente.Nivel, cliente.Ativo,
            cliente.DataCadastro, cliente.Observacao);

    public static MarcaDto ParaDto(this Marca marca) =>
        new MarcaDto { Id = marca.Id, Nome = marca.Nome, Ativa = marca.Ativa };

    public static MovimentacaoEstoqueDto ParaDto(this MovimentacaoEstoque movimentacao, string? nomeUsuario = null) =>
        new(movimentacao.Id, movimentacao.ProdutoId, movimentacao.Produto?.Nome ?? string.Empty,
            movimentacao.Tipo, movimentacao.Quantidade, movimentacao.QuantidadeAnterior,
            movimentacao.QuantidadePosterior, movimentacao.Observacao, movimentacao.UsuarioId,
            nomeUsuario ?? movimentacao.Usuario?.Nome ?? string.Empty, movimentacao.CriadoEm, movimentacao.VendaId);

    public static AlertaEstoqueDto ParaAlertaDto(this Produto produto) =>
        new(produto.Id, produto.Nome, produto.Marca?.Nome, produto.Categoria?.Nome,
            produto.QuantidadeEstoque, produto.QuantidadeDesejadaEstoque,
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
