using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface IUsuarioRepositorio
{
    Task<Usuario?> ObterPorEmailAsync(string email);
    Task<Usuario?> ObterPorIdAsync(int id);
    Task<bool> NomeExisteAsync(string nome);
    /// <summary>Contas em uso: ativas e com o e-mail confirmado. São as que recebem avisos e o resumo diário.</summary>
    Task<IReadOnlyList<int>> ListarIdsAtivosAsync(CancellationToken cancelamento = default);
    void Adicionar(Usuario usuario);
}
