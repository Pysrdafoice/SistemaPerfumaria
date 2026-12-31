using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface INotaRepositorio
{
    Task<IReadOnlyList<Nota>> ListarAsync(int? clienteId);
    Task<Nota?> ObterPorIdAsync(int id);
    void Adicionar(Nota nota);
    void Remover(Nota nota);
}
