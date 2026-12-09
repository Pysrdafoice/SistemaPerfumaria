using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface ICategoriaRepositorio
{
    Task<IReadOnlyList<Categoria>> ListarAsync();
    Task<Categoria?> ObterPorIdAsync(int id);
    Task<bool> NomeExisteAsync(string nome, int? ignorarId = null);
    Task<bool> PossuiProdutosAsync(int id);
    void Adicionar(Categoria categoria);
    void Remover(Categoria categoria);
}
