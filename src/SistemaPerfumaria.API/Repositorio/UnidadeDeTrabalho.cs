using Microsoft.EntityFrameworkCore;
using Npgsql;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Middlewares;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class UnidadeDeTrabalho : IUnidadeDeTrabalho
{
    private readonly AppDbContext _contexto;

    public UnidadeDeTrabalho(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<int> SalvarAsync(CancellationToken cancelamento = default)
    {
        try
        {
            return await _contexto.SaveChangesAsync(cancelamento);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflitoDeDadosException(
                "Os dados foram alterados por outra operação ao mesmo tempo. Recarregue e tente novamente.");
        }
        catch (DbUpdateException ex) when (EhChaveDuplicada(ex))
        {
            throw new ConflitoDeDadosException(
                "Já existe um registro com estes dados. Se for a repetição de uma operação, consulte o registro existente.");
        }
    }

    private static bool EhChaveDuplicada(DbUpdateException ex) =>
        ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}
