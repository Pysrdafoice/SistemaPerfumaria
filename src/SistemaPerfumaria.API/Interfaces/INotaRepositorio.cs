using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface INotaRepositorio
{
    Task<IReadOnlyList<Nota>> ListarAsync(int usuarioId, int? clienteId);
    Task<Nota?> ObterPorIdAsync(int id, int usuarioId);
    void Adicionar(Nota nota);
    void Remover(Nota nota);
}
