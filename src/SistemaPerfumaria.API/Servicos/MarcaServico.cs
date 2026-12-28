using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Mapeamentos;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Servicos;

public class MarcaServico : IMarcaServico
{
    private readonly IMarcaRepositorio _marcas;
    private readonly IImagemRepositorio _imagens;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public MarcaServico(
        IMarcaRepositorio marcas,
        IImagemRepositorio imagens,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _marcas = marcas;
        _imagens = imagens;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task<List<MarcaDto>> ListarAsync()
    {
        var marcas = await _marcas.ListarAsync();
        return marcas.Select(m => m.ParaDto()).ToList();
    }

    public async Task<MarcaDto> ObterPorIdAsync(int id)
    {
        var marca = await ObterOuFalharAsync(id);
        return marca.ParaDto();
    }

    public async Task<MarcaDto> CriarAsync(MarcaSalvarDto dto)
    {
        var nome = dto.Nome.Trim();

        if (await _marcas.NomeExisteAsync(nome))
            throw new InvalidOperationException($"Já existe uma marca com o nome '{nome}'.");

        var marca = new Marca { Nome = nome };
        Preencher(marca, nome, dto);
        _marcas.Adicionar(marca);
        await _unidadeDeTrabalho.SalvarAsync();

        return marca.ParaDto();
    }

    public async Task<MarcaDto> AtualizarAsync(int id, MarcaSalvarDto dto)
    {
        var marca = await ObterOuFalharAsync(id);
        var nome = dto.Nome.Trim();

        if (await _marcas.NomeExisteAsync(nome, ignorarId: id))
            throw new InvalidOperationException($"Já existe uma marca com o nome '{nome}'.");

        Preencher(marca, nome, dto);
        await _unidadeDeTrabalho.SalvarAsync();

        return marca.ParaDto();
    }

    public async Task ExcluirAsync(int id)
    {
        var marca = await ObterOuFalharAsync(id);

        if (await _marcas.PossuiProdutosAsync(id))
            throw new InvalidOperationException("Não é possível excluir uma marca que possui produtos cadastrados.");

        var imagem = await _imagens.ObterAsync(TipoImagem.Marca, id);
        if (imagem is not null)
            _imagens.Remover(imagem);

        _marcas.Remover(marca);
        await _unidadeDeTrabalho.SalvarAsync();
    }

    private static void Preencher(Marca marca, string nome, MarcaSalvarDto dto)
    {
        marca.Nome = nome;
        marca.Ativa = dto.Ativa;
        marca.PercentualDesconto = dto.PercentualDesconto.HasValue
            ? Math.Round(dto.PercentualDesconto.Value, 2)
            : null;
        marca.PrazoPagamentoDias = dto.PrazoPagamentoDias;
        marca.PedidoMinimoPontos = dto.PedidoMinimoPontos;
    }

    private async Task<Marca> ObterOuFalharAsync(int id) =>
        await _marcas.ObterPorIdAsync(id)
        ?? throw new InvalidOperationException($"Marca {id} não encontrada.");
}
