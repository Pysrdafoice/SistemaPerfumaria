using SistemaPerfumaria.Aplicacao.DTOs;

namespace SistemaPerfumaria.Aplicacao.Interfaces;

public interface IDespesaServico
{
    Task<IReadOnlyList<DespesaDto>> ListarAsync(DateOnly? de, DateOnly? ate, string? busca, int? limite);
    Task<DespesaDto> ObterPorIdAsync(int id);
    Task<DespesaDto> CriarAsync(DespesaSalvarDto dto);
    Task<DespesaDto> AtualizarAsync(int id, DespesaSalvarDto dto);
    Task ExcluirAsync(int id);
}
