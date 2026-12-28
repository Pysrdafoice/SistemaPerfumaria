using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class PedidoCompraRepositorio : IPedidoCompraRepositorio
{
    private readonly AppDbContext _contexto;

    public PedidoCompraRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<PedidoCompra>> ListarAsync(
        int? marcaId, FiltroPedidoCompra filtro, DateOnly hoje, int limite)
    {
        var consulta = _contexto.PedidosCompra
            .AsNoTracking()
            .Include(p => p.Marca)
            .Include(p => p.Itens).ThenInclude(i => i.Produto)
            .AsQueryable();

        if (marcaId.HasValue)
            consulta = consulta.Where(p => p.MarcaId == marcaId);

        consulta = filtro switch
        {
            FiltroPedidoCompra.Pendentes => consulta.Where(p => p.Situacao == SituacaoPedidoCompra.AguardandoPagamento),
            FiltroPedidoCompra.Atrasados => consulta.Where(p =>
                p.Situacao == SituacaoPedidoCompra.AguardandoPagamento && p.DataVencimento < hoje),
            FiltroPedidoCompra.Pagos => consulta.Where(p => p.Situacao == SituacaoPedidoCompra.Pago),
            _ => consulta
        };

        return await consulta
            .OrderByDescending(p => p.DataFaturamento)
            .ThenByDescending(p => p.Id)
            .Take(limite)
            .ToListAsync();
    }

    public async Task<PedidoCompra?> ObterPorIdAsync(int id) =>
        await _contexto.PedidosCompra
            .Include(p => p.Marca)
            .Include(p => p.Itens).ThenInclude(i => i.Produto)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<bool> DespesaVeioDePedidoAsync(int despesaId) =>
        await _contexto.PedidosCompra.AnyAsync(p => p.DespesaId == despesaId);

    public void Adicionar(PedidoCompra pedido) => _contexto.PedidosCompra.Add(pedido);
}
