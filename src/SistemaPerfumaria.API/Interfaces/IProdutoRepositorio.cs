using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface IProdutoRepositorio
{
    Task<IReadOnlyList<Produto>> ListarAsync(int? categoriaId, int? marcaId, string? busca);
    Task<IReadOnlyList<Produto>> ListarEstoqueBaixoAsync();
    Task<IReadOnlyList<Produto>> ObterPorIdsAsync(IReadOnlyCollection<int> ids);
    Task<Produto?> ObterPorIdAsync(int id);
    Task<bool> CodigoInternoExisteAsync(string codigoInterno, int? ignorarId = null);
    void Adicionar(Produto produto);
    void Remover(Produto produto);
}
