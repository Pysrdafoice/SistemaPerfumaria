using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

public interface IPedidoCompraRepositorio
{
    Task<IReadOnlyList<PedidoCompra>> ListarAsync(
        int? marcaId, FiltroPedidoCompra filtro, DateOnly hoje, int limite);

    /// <summary>Traz o pedido com marca e itens, já rastreado para alteração.</summary>
    Task<PedidoCompra?> ObterPorIdAsync(int id);

    /// <summary>Informa se a despesa foi criada por um pedido de compra.</summary>
    Task<bool> DespesaVeioDePedidoAsync(int despesaId);

    void Adicionar(PedidoCompra pedido);
}
