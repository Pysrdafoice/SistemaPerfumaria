using SistemaPerfumaria.Aplicacao.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.Aplicacao.Interfaces;

public interface IDespesaRepositorio
{
    Task<IReadOnlyList<Despesa>> ListarAsync(DateOnly? de, DateOnly? ate, string? busca, int limite);
    Task<Despesa?> ObterPorIdAsync(int id);
    Task<IReadOnlyList<TotalDiario>> ObterTotaisDiariosAsync(DateOnly de, DateOnly ate);
    void Adicionar(Despesa despesa);
    void Remover(Despesa despesa);
}
