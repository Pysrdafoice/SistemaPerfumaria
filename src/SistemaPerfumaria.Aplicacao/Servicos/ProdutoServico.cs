using SistemaPerfumaria.Aplicacao.DTOs;
using SistemaPerfumaria.Aplicacao.Interfaces;
using SistemaPerfumaria.Aplicacao.Mapeamentos;
using SistemaPerfumaria.Dominio.Entidades;
using SistemaPerfumaria.Dominio.Excecoes;

namespace SistemaPerfumaria.Aplicacao.Servicos;

public class ProdutoServico : IProdutoServico
{
    private readonly IProdutoRepositorio _produtos;
    private readonly IMarcaRepositorio _marcas;

    public ProdutoServico(IProdutoRepositorio produtos, IMarcaRepositorio marcas)
    {
        _produtos = produtos;
        _marcas = marcas;
    }

    public async Task<IReadOnlyList<ProdutoDto>> ListarAsync()
    {
        var produtos = await _produtos.ListarAsync();
        return produtos.Select(p => p.ParaDto()).ToList();
    }

    public async Task<ProdutoDto> ObterPorIdAsync(int id)
    {
        var produto = await ObterOuFalharAsync(id);
        return produto.ParaDto();
    }

    public async Task<ProdutoDto> CriarAsync(ProdutoSalvarDto dto)
    {
        var marca = await ObterMarcaOuFalharAsync(dto.MarcaId);
        var codigo = NormalizarCodigo(dto.CodigoInterno);
        await ValidarCodigoAsync(codigo, ignorarId: null);

        var produto = new Produto();
        Preencher(produto, dto, marca, codigo);

        await _produtos.AdicionarAsync(produto);

        return produto.ParaDto();
    }

    public async Task<ProdutoDto> AtualizarAsync(int id, ProdutoSalvarDto dto)
    {
        var produto = await ObterOuFalharAsync(id);
        var marca = await ObterMarcaOuFalharAsync(dto.MarcaId);
        var codigo = NormalizarCodigo(dto.CodigoInterno);
        await ValidarCodigoAsync(codigo, ignorarId: id);

        Preencher(produto, dto, marca, codigo);

        await _produtos.AtualizarAsync(produto);

        return produto.ParaDto();
    }

    public async Task ExcluirAsync(int id)
    {
        var produto = await ObterOuFalharAsync(id);
        await _produtos.RemoverAsync(produto);
    }

    private static void Preencher(Produto produto, ProdutoSalvarDto dto, Marca marca, string? codigo)
    {
        produto.Nome = dto.Nome.Trim();
        produto.Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? null : dto.Descricao.Trim();
        produto.CodigoInterno = codigo;
        produto.Marca = marca;
        produto.MarcaId = marca.Id;
        produto.PrecoCusto = dto.PrecoCusto;
        produto.PrecoVenda = dto.PrecoVenda;
        produto.QuantidadeEstoque = dto.QuantidadeEstoque;
        produto.EstoqueMinimo = dto.EstoqueMinimo;
        produto.Ativo = dto.Ativo;
    }

    private static string? NormalizarCodigo(string? codigo) =>
        string.IsNullOrWhiteSpace(codigo) ? null : codigo.Trim();

    private async Task ValidarCodigoAsync(string? codigo, int? ignorarId)
    {
        if (codigo is not null && await _produtos.CodigoInternoExisteAsync(codigo, ignorarId))
            throw new ExcecaoConflito($"Já existe um produto com o código interno '{codigo}'.");
    }

    private async Task<Produto> ObterOuFalharAsync(int id) =>
        await _produtos.ObterPorIdAsync(id)
        ?? throw new ExcecaoNaoEncontrada($"Produto {id} não encontrado.");

    private async Task<Marca> ObterMarcaOuFalharAsync(int marcaId) =>
        await _marcas.ObterPorIdAsync(marcaId)
        ?? throw new ExcecaoRegraDeNegocio("A marca informada não existe.");
}
