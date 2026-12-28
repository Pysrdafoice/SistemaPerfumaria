using System.Globalization;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Mapeamentos;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Servicos;

public class ProdutoServico : IProdutoServico
{
    private readonly IProdutoRepositorio _produtos;
    private readonly IMarcaRepositorio _marcas;
    private readonly ICategoriaRepositorio _categorias;
    private readonly IMovimentacaoEstoqueRepositorio _movimentacoes;
    private readonly IImagemRepositorio _imagens;
    private readonly IAuditoriaServico _auditoria;
    private readonly IUsuarioAtual _usuarioAtual;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public ProdutoServico(
        IProdutoRepositorio produtos,
        IMarcaRepositorio marcas,
        ICategoriaRepositorio categorias,
        IMovimentacaoEstoqueRepositorio movimentacoes,
        IImagemRepositorio imagens,
        IAuditoriaServico auditoria,
        IUsuarioAtual usuarioAtual,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _produtos = produtos;
        _marcas = marcas;
        _categorias = categorias;
        _movimentacoes = movimentacoes;
        _imagens = imagens;
        _auditoria = auditoria;
        _usuarioAtual = usuarioAtual;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task<IReadOnlyList<ProdutoDto>> ListarAsync(int? categoriaId, int? marcaId, string? busca)
    {
        var produtos = await _produtos.ListarAsync(categoriaId, marcaId, busca);
        return produtos.Select(p => p.ParaDto()).ToList();
    }

    public async Task<ProdutoDto> ObterPorIdAsync(int id)
    {
        var produto = await ObterOuFalharAsync(id);
        return produto.ParaDto();
    }

    public async Task<ProdutoDto> CriarAsync(ProdutoCriarDto dto)
    {
        ValidarMedida(dto);
        var marca = await ObterMarcaAsync(dto.MarcaId);
        var categoria = await ObterCategoriaAsync(dto.CategoriaId);

        var produto = new Produto();
        Preencher(produto, dto, marca, categoria);

        _produtos.Adicionar(produto);

        // A quantidade inicial entra como a primeira movimentação de estoque do produto,
        // gravada junto com o cadastro: ou salva os dois, ou nenhum.
        if (dto.QuantidadeInicial > 0)
        {
            var usuarioId = _usuarioAtual.Id
                ?? throw new InvalidOperationException("Usuário não identificado.");

            produto.QuantidadeEstoque = dto.QuantidadeInicial;

            _movimentacoes.Adicionar(new MovimentacaoEstoque
            {
                Produto = produto,
                Tipo = TipoMovimentacaoEstoque.Entrada,
                Quantidade = dto.QuantidadeInicial,
                QuantidadeAnterior = 0,
                QuantidadePosterior = dto.QuantidadeInicial,
                Observacao = "Estoque inicial informado no cadastro do produto.",
                UsuarioId = usuarioId
            });
        }

        await _unidadeDeTrabalho.SalvarAsync();

        return produto.ParaDto();
    }

    public async Task<ProdutoDto> AtualizarAsync(int id, ProdutoSalvarDto dto)
    {
        var produto = await ObterOuFalharAsync(id);

        ValidarMedida(dto);
        var marca = await ObterMarcaAsync(dto.MarcaId);
        var categoria = await ObterCategoriaAsync(dto.CategoriaId);

        var custoAnterior = produto.PrecoCusto;
        var vendaAnterior = produto.PrecoVenda;

        Preencher(produto, dto, marca, categoria);
        RegistrarAlteracaoDePreco(produto, custoAnterior, vendaAnterior);

        await _unidadeDeTrabalho.SalvarAsync();

        return produto.ParaDto();
    }

    public async Task ExcluirAsync(int id)
    {
        var produto = await ObterOuFalharAsync(id);

        if (await _movimentacoes.ProdutoPossuiMovimentacoesAsync(id))
            throw new InvalidOperationException(
                "Este produto possui movimentações de estoque e não pode ser excluído. Desative-o.");

        _auditoria.Registrar(
            AcaoAuditoria.ExclusaoProduto, nameof(Produto), id, $"Produto excluído: {produto.Nome}");

        var imagem = await _imagens.ObterAsync(TipoImagem.Produto, id);
        if (imagem is not null)
            _imagens.Remover(imagem);

        _produtos.Remover(produto);
        await _unidadeDeTrabalho.SalvarAsync();
    }

    // Não altera QuantidadeEstoque: o estoque só muda por movimentação.
    private static void Preencher(
        Produto produto, ProdutoSalvarDto dto, Marca? marca, Categoria? categoria)
    {
        produto.Nome = dto.Nome.Trim();
        produto.Descricao = NormalizarTexto(dto.Descricao);
        produto.CodigoCatalogo = NormalizarTexto(dto.CodigoCatalogo);
        produto.Medida = dto.Medida;
        produto.Unidade = dto.Unidade;
        produto.Marca = marca;
        produto.MarcaId = marca?.Id;
        produto.Categoria = categoria;
        produto.CategoriaId = categoria?.Id;
        produto.PrecoCusto = dto.PrecoCusto;
        produto.PrecoVenda = dto.PrecoVenda;
        produto.QuantidadeDesejadaEstoque = dto.QuantidadeDesejadaEstoque;
        produto.Ativo = dto.Ativo;
    }

    private void RegistrarAlteracaoDePreco(Produto produto, decimal custoAnterior, decimal vendaAnterior)
    {
        var alteracoes = new List<string>();

        if (custoAnterior != produto.PrecoCusto)
            alteracoes.Add($"custo de {Formatar(custoAnterior)} para {Formatar(produto.PrecoCusto)}");

        if (vendaAnterior != produto.PrecoVenda)
            alteracoes.Add($"venda de {Formatar(vendaAnterior)} para {Formatar(produto.PrecoVenda)}");

        if (alteracoes.Count == 0)
            return;

        _auditoria.Registrar(
            AcaoAuditoria.AlteracaoPreco,
            nameof(Produto),
            produto.Id,
            "Preço alterado: " + string.Join("; ", alteracoes) + ".");
    }

    private static string Formatar(decimal valor) =>
        valor.ToString("0.00", CultureInfo.InvariantCulture);

    private static string? NormalizarTexto(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    private static void ValidarMedida(ProdutoSalvarDto dto)
    {
        if (dto.Medida.HasValue != dto.Unidade.HasValue)
            throw new InvalidOperationException(
                "Informe a medida e a unidade juntas, ou deixe as duas em branco.");
    }

    private async Task<Produto> ObterOuFalharAsync(int id) =>
        await _produtos.ObterPorIdAsync(id)
        ?? throw new InvalidOperationException($"Produto {id} não encontrado.");

    private async Task<Marca?> ObterMarcaAsync(int? marcaId)
    {
        if (marcaId is null)
            return null;

        return await _marcas.ObterPorIdAsync(marcaId.Value)
            ?? throw new InvalidOperationException("A marca informada não existe.");
    }

    private async Task<Categoria?> ObterCategoriaAsync(int? categoriaId)
    {
        if (categoriaId is null)
            return null;

        return await _categorias.ObterPorIdAsync(categoriaId.Value)
            ?? throw new InvalidOperationException("A categoria informada não existe.");
    }
}
