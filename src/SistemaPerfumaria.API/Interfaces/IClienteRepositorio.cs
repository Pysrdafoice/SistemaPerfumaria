using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface IClienteRepositorio
{
    Task<IReadOnlyList<Cliente>> ListarAsync(string? busca);
    Task<Cliente?> ObterPorIdAsync(int id);
    void Adicionar(Cliente cliente);
    void Remover(Cliente cliente);
}
