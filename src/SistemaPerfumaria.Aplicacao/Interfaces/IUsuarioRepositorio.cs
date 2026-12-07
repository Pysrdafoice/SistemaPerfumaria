using SistemaPerfumaria.Dominio.Entidades;

namespace SistemaPerfumaria.Aplicacao.Interfaces;

public interface IUsuarioRepositorio
{
    Task<Usuario?> ObterPorEmailAsync(string email);
    Task AdicionarAsync(Usuario usuario);
    Task AtualizarAsync(Usuario usuario);
}
