namespace SistemaPerfumaria.API.Regras;

/// <summary>
/// Data local da loja (Brasília / Bahia, UTC-3, sem horário de verão).
/// Usada para vencimentos e atrasos. Os horários gravados continuam em UTC.
/// </summary>
public static class HorarioBrasil
{
    private static readonly TimeSpan Deslocamento = TimeSpan.FromHours(-3);

    public static DateOnly Hoje(DateTime agoraUtc) =>
        DateOnly.FromDateTime(agoraUtc.Add(Deslocamento));
}
