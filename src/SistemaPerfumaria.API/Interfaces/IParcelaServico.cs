using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

public interface IParcelaServico
{
    Task<IReadOnlyList<ContaReceberDto>> ListarAsync(
        int? clienteId,
        SituacaoParcela? situacao,
        bool somenteVencidas,
        DateOnly? vencimentoDe,
        DateOnly? vencimentoAte,
        int? limite);

    Task<ParcelaDto> ObterPorIdAsync(int id);
    Task<ResultadoIdempotente<ParcelaDto>> RegistrarPagamentoAsync(int parcelaId, PagamentoCriarDto dto);
}
