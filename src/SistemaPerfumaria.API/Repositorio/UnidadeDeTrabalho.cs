using Microsoft.EntityFrameworkCore;
using Npgsql;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class UnidadeDeTrabalho : IUnidadeDeTrabalho
{
    private readonly AppDbContext _contexto;

    public UnidadeDeTrabalho(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<int> SalvarAsync()
    {
        try
        {
            return await _contexto.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new InvalidOperationException(
                "Os dados foram alterados por outra operação ao mesmo tempo. Recarregue e tente novamente.");
        }
        catch (DbUpdateException ex) when (EhChaveDuplicada(ex))
        {
            throw new InvalidOperationException(
                "Já existe um registro com estes dados. Se for a repetição de uma operação, consulte o registro existente.");
        }
    }

    public async Task ExecutarEmTransacaoAsync(Func<Task> operacao)
    {
        var estrategia = _contexto.Database.CreateExecutionStrategy();

        await estrategia.ExecuteAsync(async () =>
        {
            await using var transacao = await _contexto.Database.BeginTransactionAsync();
            await operacao();
            await transacao.CommitAsync();
        });
    }

    private static bool EhChaveDuplicada(DbUpdateException ex) =>
        ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}
