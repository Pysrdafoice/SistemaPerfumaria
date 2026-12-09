using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

public interface IVendaRepositorio
{
    Task<IReadOnlyList<Venda>> ListarAsync(
        int? clienteId,
        TipoVenda? tipo,
        SituacaoVenda? situacao,
        DateTime? de,
        DateTime? ateExclusivo,
        int limite);

    /// <summary>Venda completa (itens, parcelas e pagamentos), pronta para ser alterada.</summary>
    Task<Venda?> ObterPorIdAsync(int id);

    /// <summary>Venda completa, somente para consulta.</summary>
    Task<Venda?> ObterPorChaveAsync(Guid chaveIdempotencia);

    Task<bool> ClientePossuiVendasAsync(int clienteId);
    void Adicionar(Venda venda);
}
