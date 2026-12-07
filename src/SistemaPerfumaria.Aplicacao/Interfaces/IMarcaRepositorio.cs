using SistemaPerfumaria.Dominio.Entidades;

namespace SistemaPerfumaria.Aplicacao.Interfaces;

public interface IMarcaRepositorio
{
    Task<IReadOnlyList<Marca>> ListarAsync();
    Task<Marca?> ObterPorIdAsync(int id);
    Task<bool> NomeExisteAsync(string nome, int? ignorarId = null);
    Task<bool> PossuiProdutosAsync(int id);
    Task AdicionarAsync(Marca marca);
    Task AtualizarAsync(Marca marca);
    Task RemoverAsync(Marca marca);
}
