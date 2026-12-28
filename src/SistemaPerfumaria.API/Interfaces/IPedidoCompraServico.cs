using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

public interface IPedidoCompraServico
{
    Task<IReadOnlyList<PedidoCompraDto>> ListarAsync(int? marcaId, FiltroPedidoCompra filtro, int? limite);
    Task<PedidoCompraDto> ObterPorIdAsync(int id);
    Task<PedidoCompraDto> CriarAsync(PedidoCompraCriarDto dto);
    Task<PedidoCompraDto> PagarAsync(int id, PagarPedidoCompraDto dto);
}
