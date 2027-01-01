using Microsoft.Extensions.Diagnostics.HealthChecks;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Configuracoes;

/// <summary>Só diz se o banco responde. O motivo da falha não sai na resposta pública.</summary>
public class BancoHealthCheck : IHealthCheck
{
    private readonly AppDbContext _contexto;

    public BancoHealthCheck(AppDbContext contexto) => _contexto = contexto;

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext contexto, CancellationToken cancelamento = default) =>
        await _contexto.Database.CanConnectAsync(cancelamento)
            ? HealthCheckResult.Healthy()
            : new HealthCheckResult(contexto.Registration.FailureStatus, "O banco de dados não respondeu.");
}
