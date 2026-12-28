using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.API.Interfaces;

public interface IPainelServico
{
    Task<IReadOnlyList<RankingClienteDto>> ObterRankingClientesAsync(DateOnly? de, DateOnly? ate, int? limite);

    Task<VendasPorGrupoDto> ObterVendasPorGrupoAsync(DateOnly? de, DateOnly? ate);
}
