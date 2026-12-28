using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class AcertoRepositorio : IAcertoRepositorio
{
    private readonly AppDbContext _contexto;

    public AcertoRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<AcertoMarcaBase>> ListarMarcasAsync() =>
        await _contexto.Marcas
            .AsNoTracking()
            .OrderBy(m => m.Nome)
            .Select(m => new AcertoMarcaBase(m.Id, m.Nome, m.Ativa))
            .ToListAsync();

    public async Task<IReadOnlyList<AcertoProdutoBase>> ListarProdutosAsync() =>
        await _contexto.Produtos
            .AsNoTracking()
            .OrderBy(p => p.Nome)
            .Select(p => new AcertoProdutoBase(
                p.Id, p.Nome, p.MarcaId, p.PrecoCusto, p.PrecoVenda, p.QuantidadeEstoque))
            .ToListAsync();

    public async Task<IReadOnlyList<AcertoItemVendido>> ListarItensVendidosAsync(
        DateTime deUtc, DateTime ateExclusivoUtc) =>
        await _contexto.ItensVenda
            .AsNoTracking()
            .Where(i => i.Venda.Situacao != SituacaoVenda.Cancelada
                        && i.Venda.CriadoEm >= deUtc
                        && i.Venda.CriadoEm < ateExclusivoUtc)
            .Select(i => new AcertoItemVendido(i.ProdutoId, i.Quantidade, i.PrecoUnitario, i.CustoUnitario))
            .ToListAsync();

    public async Task<IReadOnlyList<PedidoCompra>> ListarPedidosAsync(DateOnly de, DateOnly ate) =>
        await _contexto.PedidosCompra
            .AsNoTracking()
            .Include(p => p.Itens)
            .Where(p => p.Situacao == SituacaoPedidoCompra.AguardandoPagamento
                        || (p.DataFaturamento >= de && p.DataFaturamento <= ate)
                        || (p.DataPagamento != null && p.DataPagamento >= de && p.DataPagamento <= ate))
            .OrderBy(p => p.DataVencimento)
            .ThenBy(p => p.Id)
            .ToListAsync();
}
