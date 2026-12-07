using SistemaPerfumaria.Aplicacao.DTOs;
using SistemaPerfumaria.Aplicacao.Interfaces;
using SistemaPerfumaria.Aplicacao.Mapeamentos;
using SistemaPerfumaria.Dominio.Entidades;
using SistemaPerfumaria.Dominio.Excecoes;

namespace SistemaPerfumaria.Aplicacao.Servicos;

public class MarcaServico : IMarcaServico
{
    private readonly IMarcaRepositorio _marcas;

    public MarcaServico(IMarcaRepositorio marcas)
    {
        _marcas = marcas;
    }

    public async Task<IReadOnlyList<MarcaDto>> ListarAsync()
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
            throw new ExcecaoConflito($"Já existe uma marca com o nome '{nome}'.");

        var marca = new Marca { Nome = nome, Ativa = dto.Ativa };
        await _marcas.AdicionarAsync(marca);

        return marca.ParaDto();
    }

    public async Task<MarcaDto> AtualizarAsync(int id, MarcaSalvarDto dto)
    {
        var marca = await ObterOuFalharAsync(id);
        var nome = dto.Nome.Trim();

        if (await _marcas.NomeExisteAsync(nome, ignorarId: id))
            throw new ExcecaoConflito($"Já existe uma marca com o nome '{nome}'.");

        marca.Nome = nome;
        marca.Ativa = dto.Ativa;
        await _marcas.AtualizarAsync(marca);

        return marca.ParaDto();
    }

    public async Task ExcluirAsync(int id)
    {
        var marca = await ObterOuFalharAsync(id);

        if (await _marcas.PossuiProdutosAsync(id))
            throw new ExcecaoConflito("Não é possível excluir uma marca que possui produtos cadastrados.");

        await _marcas.RemoverAsync(marca);
    }

    private async Task<Marca> ObterOuFalharAsync(int id) =>
        await _marcas.ObterPorIdAsync(id)
        ?? throw new ExcecaoNaoEncontrada($"Marca {id} não encontrada.");
}
