namespace SistemaPerfumaria.API.Configuracoes;

/// <summary>Os quatro ambientes do projeto: Development, Testing, Staging e Production.</summary>
public static class Ambientes
{
    public const string Testing = "Testing";

    /// <summary>Lista do que é permitido, não do que é proibido: produção e nomes desconhecidos ficam de fora.</summary>
    public static bool PermiteFerramentasDeTeste(this IHostEnvironment ambiente) =>
        ambiente.IsDevelopment() || ambiente.IsEnvironment(Testing) || ambiente.IsStaging();

    /// <summary>Um nome digitado errado carregaria a configuração errada em silêncio.</summary>
    public static void Validar(IHostEnvironment ambiente)
    {
        if (!ambiente.IsProduction() && !ambiente.PermiteFerramentasDeTeste())
            throw new InvalidOperationException(
                $"ASPNETCORE_ENVIRONMENT '{ambiente.EnvironmentName}' é desconhecido. " +
                "Use Development, Testing, Staging ou Production.");
    }
}
