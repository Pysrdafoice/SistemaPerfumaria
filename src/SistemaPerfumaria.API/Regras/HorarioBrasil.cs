namespace SistemaPerfumaria.API.Regras;

/// <summary>
/// Data local da loja (Brasília / Bahia, UTC-3, sem horário de verão).
/// Usada para vencimentos, atrasos e extratos. Os horários gravados continuam em UTC.
/// </summary>
public static class HorarioBrasil
{
    private static readonly TimeSpan Deslocamento = TimeSpan.FromHours(-3);

    public static DateOnly Hoje(DateTime agoraUtc) => ParaDataLocal(agoraUtc);

    /// <summary>Dia local em que um instante gravado em UTC aconteceu.</summary>
    public static DateOnly ParaDataLocal(DateTime instanteUtc) =>
        DateOnly.FromDateTime(instanteUtc.Add(Deslocamento));

    /// <summary>Hora do relógio da loja em um instante UTC.</summary>
    public static TimeOnly HoraLocal(DateTime instanteUtc) =>
        TimeOnly.FromDateTime(instanteUtc.Add(Deslocamento));

    /// <summary>Instante UTC em que o dia local começa (meia-noite local).</summary>
    public static DateTime InicioDoDiaUtc(DateOnly dataLocal) =>
        DateTime.SpecifyKind(
            dataLocal.ToDateTime(TimeOnly.MinValue).Subtract(Deslocamento),
            DateTimeKind.Utc);
}
