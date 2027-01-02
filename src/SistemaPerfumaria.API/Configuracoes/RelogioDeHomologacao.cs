namespace SistemaPerfumaria.API.Configuracoes;

/// <summary>
/// Relógio do sistema, que uma execução manual pode adiantar ou atrasar só para ela mesma.
/// Não é registrado em produção.
/// </summary>
public sealed class RelogioDeHomologacao : TimeProvider
{
    private readonly AsyncLocal<TimeSpan> _diferenca = new();

    public override DateTimeOffset GetUtcNow() => base.GetUtcNow() + _diferenca.Value;

    /// <summary>Vale para a tarefa atual e as que ela iniciar. Requisições e ciclos automáticos não são afetados.</summary>
    public void Simular(DateTime instanteUtc) => _diferenca.Value = instanteUtc - base.GetUtcNow().UtcDateTime;
}
