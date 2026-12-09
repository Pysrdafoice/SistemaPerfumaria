using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Mapeamentos;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Servicos;

public class CategoriaServico : ICategoriaServico
{
    private readonly ICategoriaRepositorio _categorias;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public CategoriaServico(ICategoriaRepositorio categorias, IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _categorias = categorias;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task<IReadOnlyList<CategoriaDto>> ListarAsync()
    {
        var categorias = await _categorias.ListarAsync();
        return categorias.Select(c => c.ParaDto()).ToList();
    }

    public async Task<CategoriaDto> ObterPorIdAsync(int id)
    {
        var categoria = await ObterOuFalharAsync(id);
        return categoria.ParaDto();
    }

    public async Task<CategoriaDto> CriarAsync(CategoriaSalvarDto dto)
    {
        var nome = dto.Nome.Trim();

        if (await _categorias.NomeExisteAsync(nome))
            throw new InvalidOperationException($"Já existe uma categoria com o nome '{nome}'.");

        var categoria = new Categoria { Nome = nome, Ativa = dto.Ativa };
        _categorias.Adicionar(categoria);
        await _unidadeDeTrabalho.SalvarAsync();

        return categoria.ParaDto();
    }

    public async Task<CategoriaDto> AtualizarAsync(int id, CategoriaSalvarDto dto)
    {
        var categoria = await ObterOuFalharAsync(id);
        var nome = dto.Nome.Trim();

        if (await _categorias.NomeExisteAsync(nome, ignorarId: id))
            throw new InvalidOperationException($"Já existe uma categoria com o nome '{nome}'.");

        categoria.Nome = nome;
        categoria.Ativa = dto.Ativa;
        await _unidadeDeTrabalho.SalvarAsync();

        return categoria.ParaDto();
    }

    public async Task ExcluirAsync(int id)
    {
        var categoria = await ObterOuFalharAsync(id);

        if (await _categorias.PossuiProdutosAsync(id))
            throw new InvalidOperationException("Não é possível excluir uma categoria que possui produtos cadastrados.");

        _categorias.Remover(categoria);
        await _unidadeDeTrabalho.SalvarAsync();
    }

    private async Task<Categoria> ObterOuFalharAsync(int id) =>
        await _categorias.ObterPorIdAsync(id)
        ?? throw new InvalidOperationException($"Categoria {id} não encontrada.");
}
