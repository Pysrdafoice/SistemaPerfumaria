using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface IUsuarioRepositorio
{
    Task<Usuario?> ObterPorEmailAsync(string email);
    Task<Usuario?> ObterPorIdAsync(int id);
    Task<bool> NomeExisteAsync(string nome);
    Task<IReadOnlyList<int>> ListarIdsAtivosAsync(CancellationToken cancelamento = default);
    void Adicionar(Usuario usuario);
}
