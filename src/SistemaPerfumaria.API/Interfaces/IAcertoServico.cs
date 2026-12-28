using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.API.Interfaces;

public interface IAcertoServico
{
    /// <summary>Acerto do mês por marca. Sem ano e mês: o mês atual.</summary>
    Task<AcertoMensalDto> ObterMensalAsync(int? ano, int? mes);
}
