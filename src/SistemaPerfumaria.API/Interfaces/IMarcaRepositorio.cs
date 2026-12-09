using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface IMarcaRepositorio
{
    Task<IReadOnlyList<Marca>> ListarAsync();
    Task<Marca?> ObterPorIdAsync(int id);
    Task<bool> NomeExisteAsync(string nome, int? ignorarId = null);
    Task<bool> PossuiProdutosAsync(int id);
    void Adicionar(Marca marca);
    void Remover(Marca marca);
}
