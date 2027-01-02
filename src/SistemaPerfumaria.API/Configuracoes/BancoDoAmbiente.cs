using Npgsql;

namespace SistemaPerfumaria.API.Configuracoes;

/// <summary>Impede que um ambiente de teste use, limpe ou apague o banco de outro.</summary>
public static class BancoDoAmbiente
{
    public const string ChaveAutorizacao = "Ambiente:BancoRemotoAutorizado";

    /// <summary>Só bancos com estes nomes podem ser apagados e recriados.</summary>
    private static readonly string[] PrefixosRecriaveis = ["perfumaria_teste", "perfumaria_homologacao"];

    /// <summary>
    /// Fora de produção, um banco que não é local precisa estar escrito também na autorização, como usuario@host.
    /// O host sozinho não basta: no Supabase, o mesmo pooler atende vários projetos.
    /// </summary>
    public static void Conferir(IHostEnvironment ambiente, string conexao, string? remotoAutorizado)
    {
        var banco = new NpgsqlConnectionStringBuilder(conexao);
        if (ambiente.IsProduction() || EhLocal(banco))
            return;

        if (ambiente.IsEnvironment(Ambientes.Testing))
            throw new InvalidOperationException("O ambiente Testing só usa PostgreSQL local.");

        if (!string.Equals($"{banco.Username}@{banco.Host}", remotoAutorizado, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                $"O ambiente {ambiente.EnvironmentName} aponta para um banco remoto. Se ele for exclusivo deste ambiente, " +
                $"e nunca o de produção, autorize com {ChaveAutorizacao}=<usuario>@<host>.");
    }

    /// <summary>Recriar apaga tudo, então aceita só banco local com nome de teste, mesmo que o remoto esteja autorizado.</summary>
    public static void ConferirRecriacao(IHostEnvironment ambiente, string conexao)
    {
        var banco = new NpgsqlConnectionStringBuilder(conexao);
        if (!ambiente.PermiteFerramentasDeTeste() || !EhLocal(banco)
            || !PrefixosRecriaveis.Any(p => banco.Database?.StartsWith(p, StringComparison.Ordinal) == true))
            throw new InvalidOperationException(
                "Só é possível recriar um banco local, fora de produção, com nome iniciado por " +
                string.Join(" ou ", PrefixosRecriaveis) + ".");
    }

    private static bool EhLocal(NpgsqlConnectionStringBuilder banco) =>
        banco.Host is "localhost" or "127.0.0.1" or "::1";
}
