namespace SistemaPerfumaria.API.Repositorio;

/// <summary>
/// Monta padrões para ILIKE tratando os curingas digitados pelo usuário como texto literal.
/// </summary>
internal static class PadraoBusca
{
    public static string Contendo(string termo) =>
        $"%{termo.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_")}%";
}
