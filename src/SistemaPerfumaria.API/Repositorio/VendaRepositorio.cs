using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class VendaRepositorio : IVendaRepositorio
{
    private readonly AppDbContext _contexto;

    public VendaRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<Venda>> ListarAsync(
        int? clienteId,
        TipoVenda? tipo,
        SituacaoVenda? situacao,
        DateTime? de,
        DateTime? ateExclusivo,
        int limite)
    {
        var consulta = _contexto.Vendas
            .AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Parcelas)
            .AsQueryable();

        if (clienteId.HasValue)
            consulta = consulta.Where(v => v.ClienteId == clienteId);

        if (tipo.HasValue)
            consulta = consulta.Where(v => v.Tipo == tipo);

        if (situacao.HasValue)
            consulta = consulta.Where(v => v.Situacao == situacao);

        if (de.HasValue)
            consulta = consulta.Where(v => v.CriadoEm >= de);

        if (ateExclusivo.HasValue)
            consulta = consulta.Where(v => v.CriadoEm < ateExclusivo);

        return await consulta
            .OrderByDescending(v => v.CriadoEm)
            .ThenByDescending(v => v.Id)
            .Take(limite)
            .ToListAsync();
    }

    public async Task<Venda?> ObterPorIdAsync(int id) =>
        await _contexto.Vendas
            .Include(v => v.Cliente)
            .Include(v => v.Itens).ThenInclude(i => i.Produto)
            .Include(v => v.Parcelas).ThenInclude(p => p.Pagamentos)
            .AsSplitQuery()
            .FirstOrDefaultAsync(v => v.Id == id);

    public async Task<Venda?> ObterPorChaveAsync(Guid chaveIdempotencia) =>
        await _contexto.Vendas
            .AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Itens).ThenInclude(i => i.Produto)
            .Include(v => v.Parcelas).ThenInclude(p => p.Pagamentos)
            .AsSplitQuery()
            .FirstOrDefaultAsync(v => v.ChaveIdempotencia == chaveIdempotencia);

    public async Task<bool> ClientePossuiVendasAsync(int clienteId) =>
        await _contexto.Vendas.AnyAsync(v => v.ClienteId == clienteId);

    public void Adicionar(Venda venda) => _contexto.Vendas.Add(venda);
}
