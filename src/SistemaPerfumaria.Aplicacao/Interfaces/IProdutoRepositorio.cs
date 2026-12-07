using SistemaPerfumaria.Dominio.Entidades;

namespace SistemaPerfumaria.Aplicacao.Interfaces;

public interface IProdutoRepositorio
{
    Task<IReadOnlyList<Produto>> ListarAsync();
    Task<Produto?> ObterPorIdAsync(int id);
    Task<bool> CodigoInternoExisteAsync(string codigoInterno, int? ignorarId = null);
    Task AdicionarAsync(Produto produto);
    Task AtualizarAsync(Produto produto);
    Task RemoverAsync(Produto produto);
}
