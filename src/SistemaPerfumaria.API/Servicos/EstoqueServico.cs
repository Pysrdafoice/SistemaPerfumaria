using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Mapeamentos;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Servicos;

public class EstoqueServico : IEstoqueServico
{
    private readonly IProdutoRepositorio _produtos;
    private readonly IMovimentacaoEstoqueRepositorio _movimentacoes;
    private readonly IAuditoriaServico _auditoria;
    private readonly IUsuarioAtual _usuarioAtual;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public EstoqueServico(
        IProdutoRepositorio produtos,
        IMovimentacaoEstoqueRepositorio movimentacoes,
        IAuditoriaServico auditoria,
        IUsuarioAtual usuarioAtual,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _produtos = produtos;
        _movimentacoes = movimentacoes;
        _auditoria = auditoria;
        _usuarioAtual = usuarioAtual;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task<MovimentacaoEstoqueDto> RegistrarEntradaAsync(MovimentarEstoqueDto dto)
    {
        var usuarioId = ObterUsuarioId();
        var produto = await ObterProdutoOuFalharAsync(dto.ProdutoId);

        var anterior = produto.QuantidadeEstoque;

        if ((long)anterior + dto.Quantidade > int.MaxValue)
            throw new InvalidOperationException("A quantidade informada ultrapassa o limite do estoque.");

        return await GravarAsync(
            produto, TipoMovimentacaoEstoque.Entrada, dto.Quantidade,
            anterior, anterior + dto.Quantidade, dto.Observacao, usuarioId);
    }

    public async Task<MovimentacaoEstoqueDto> RegistrarSaidaAsync(MovimentarEstoqueDto dto)
    {
        var usuarioId = ObterUsuarioId();
        var produto = await ObterProdutoOuFalharAsync(dto.ProdutoId);

        var anterior = produto.QuantidadeEstoque;

        if (dto.Quantidade > anterior)
            throw new InvalidOperationException($"Estoque insuficiente. Disponível: {anterior}.");

        return await GravarAsync(
            produto, TipoMovimentacaoEstoque.Saida, dto.Quantidade,
            anterior, anterior - dto.Quantidade, dto.Observacao, usuarioId);
    }

    public async Task<MovimentacaoEstoqueDto> RegistrarAjusteAsync(AjusteEstoqueDto dto)
    {
        var usuarioId = ObterUsuarioId();
        var produto = await ObterProdutoOuFalharAsync(dto.ProdutoId);

        var anterior = produto.QuantidadeEstoque;
        var diferenca = Math.Abs(dto.QuantidadeContada - anterior);

        if (diferenca == 0)
            throw new InvalidOperationException("A quantidade contada é igual ao estoque atual. Nada a ajustar.");

        var observacao = dto.Observacao.Trim();

        _auditoria.Registrar(
            AcaoAuditoria.AjusteEstoque,
            nameof(Produto),
            produto.Id,
            $"Estoque ajustado de {anterior} para {dto.QuantidadeContada}. Motivo: {observacao}");

        return await GravarAsync(
            produto, TipoMovimentacaoEstoque.Ajuste, diferenca,
            anterior, dto.QuantidadeContada, observacao, usuarioId);
    }

    public async Task<List<MovimentacaoEstoqueDto>> ListarMovimentacoesAsync(
        int? produtoId, TipoMovimentacaoEstoque? tipo, DateTime? de, DateTime? ate, int? limite)
    {
        // "de" e "ate" são datas: o filtro cobre os dias inteiros (em UTC).
        var inicio = de?.Date;
        var fimExclusivo = ate?.Date.AddDays(1);

        var movimentacoes = await _movimentacoes.ListarAsync(
            produtoId, tipo, inicio, fimExclusivo, Math.Clamp(limite ?? 100, 1, 500));

        return movimentacoes.Select(m => m.ParaDto()).ToList();
    }

    public async Task<MovimentacaoEstoqueDto> ObterMovimentacaoAsync(int id)
    {
        var movimentacao = await _movimentacoes.ObterPorIdAsync(id)
            ?? throw new InvalidOperationException($"Movimentação {id} não encontrada.");

        return movimentacao.ParaDto();
    }

    public async Task<List<AlertaEstoqueDto>> ListarAlertasAsync()
    {
        var produtos = await _produtos.ListarEstoqueBaixoAsync();
        return produtos.Select(p => p.ParaAlertaDto()).ToList();
    }

    // Grava a movimentação e o novo saldo do produto na mesma operação: ou salva os dois, ou nenhum.
    private async Task<MovimentacaoEstoqueDto> GravarAsync(
        Produto produto,
        TipoMovimentacaoEstoque tipo,
        int quantidade,
        int anterior,
        int posterior,
        string? observacao,
        int usuarioId)
    {
        produto.QuantidadeEstoque = posterior;

        var movimentacao = new MovimentacaoEstoque
        {
            Produto = produto,
            ProdutoId = produto.Id,
            Tipo = tipo,
            Quantidade = quantidade,
            QuantidadeAnterior = anterior,
            QuantidadePosterior = posterior,
            Observacao = string.IsNullOrWhiteSpace(observacao) ? null : observacao.Trim(),
            UsuarioId = usuarioId
        };

        _movimentacoes.Adicionar(movimentacao);
        await _unidadeDeTrabalho.SalvarAsync();

        return movimentacao.ParaDto(_usuarioAtual.Nome);
    }

    private int ObterUsuarioId() =>
        _usuarioAtual.Id ?? throw new InvalidOperationException("Usuário não identificado.");

    private async Task<Produto> ObterProdutoOuFalharAsync(int produtoId) =>
        await _produtos.ObterPorIdAsync(produtoId)
        ?? throw new InvalidOperationException($"Produto {produtoId} não encontrado.");
}
