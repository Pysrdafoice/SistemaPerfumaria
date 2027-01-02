using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface IExecucaoResumoRepositorio
{
    /// <summary>Da mais nova para a mais antiga.</summary>
    Task<List<ExecucaoResumo>> ListarRecentesAsync(int quantidade, CancellationToken cancelamento = default);

    void Adicionar(ExecucaoResumo execucao);
}
