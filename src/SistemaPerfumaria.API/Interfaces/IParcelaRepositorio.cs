using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

public interface IParcelaRepositorio
{
    Task<IReadOnlyList<Parcela>> ListarAsync(
        int? clienteId,
        SituacaoParcela? situacao,
        bool somenteVencidas,
        DateOnly hoje,
        DateOnly? vencimentoDe,
        DateOnly? vencimentoAte,
        int limite);

    /// <summary>Parcela com pagamentos e com as demais parcelas da venda, pronta para ser alterada.</summary>
    Task<Parcela?> ObterPorIdAsync(int id);
}
