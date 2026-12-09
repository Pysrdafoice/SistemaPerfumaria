using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

public interface IVendaServico
{
    Task<IReadOnlyList<VendaResumoDto>> ListarAsync(
        int? clienteId, TipoVenda? tipo, SituacaoVenda? situacao, DateTime? de, DateTime? ate, int? limite);

    Task<VendaDto> ObterPorIdAsync(int id);
    Task<ResultadoIdempotente<VendaDto>> CriarAsync(VendaCriarDto dto);
    Task<VendaDto> CancelarAsync(int id, VendaCancelarDto dto);
}
