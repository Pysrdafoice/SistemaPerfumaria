using SistemaPerfumaria.Aplicacao.DTOs;
using SistemaPerfumaria.Aplicacao.Interfaces;
using SistemaPerfumaria.Dominio.Entidades;

namespace SistemaPerfumaria.Aplicacao.Servicos;

public class MarcaServico : IMarcaServico
{
    private readonly IMarcaRepositorio _repositorio;

    public MarcaServico(IMarcaRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<MarcaDto> ListarAsync()
    {
        var marcas = await _repositorio.ListarAsync();
        return marcas.Select(m => m.MarcaDto).ToList();
    }

    public async Task<MarcaDto> ObterPorIdAsync(int id)
    {
        var marca = await ObterOuFalharAsync(id);
        return marca.MarcaDto();
    }

    public async Task<MarcaDto> CriarAsync(MarcaDto dto)
    {
        var nome = dto.Nome.Trim();

        if (await _repositorio.NomeExisteAsync(nome))
            throw new Exception($"Já existe uma marca com o nome '{nome}'.");

        var marca = new Marca { Nome = nome, Ativa = dto.Ativa };
        await _repositorio.AdicionarAsync(marca);

        return marca.MarcaDto();
    }

    public async Task<MarcaDto> AtualizarAsync(int id, MarcaDto dto)
    {
        var marca = await ObterOuFalharAsync(id);
        var nome = dto.Nome.Trim();

        if (await _repositorio.NomeExisteAsync(nome, ignorarId: id))
            throw new Exception($"Já existe uma marca com o nome '{nome}'.");

        marca.Nome = nome;
        marca.Ativa = dto.Ativa;
        await _repositorio.AtualizarAsync(marca);

        return marca.MarcaDto();
    }

    public async Task ExcluirAsync(int id)
    {
        var marca = await ObterOuFalharAsync(id);

        if (await _repositorio.PossuiProdutosAsync(id))
            throw new Exception("Não é possível excluir uma marca que possui produtos cadastrados.");

        await _repositorio.RemoverAsync(marca);
    }

    private async Task<Marca> ObterOuFalharAsync(int id) =>
        await _repositorio.ObterPorIdAsync(id)
        ?? throw new Exception($"Marca {id} não encontrada.");
}
