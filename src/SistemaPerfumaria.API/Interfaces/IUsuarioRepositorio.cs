using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface IUsuarioRepositorio
{
    Task<Usuario?> ObterPorEmailAsync(string email);
    Task<bool> NomeExisteAsync(string nome);
    void Adicionar(Usuario usuario);
}
