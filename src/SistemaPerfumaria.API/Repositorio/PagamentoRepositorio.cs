using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class PagamentoRepositorio : IPagamentoRepositorio
{
    private readonly AppDbContext _contexto;

    public PagamentoRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<Pagamento?> ObterPorChaveAsync(Guid chaveIdempotencia) =>
        await _contexto.Pagamentos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ChaveIdempotencia == chaveIdempotencia);
}
