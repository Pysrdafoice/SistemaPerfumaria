namespace SistemaPerfumaria.API.Regras;

/// <summary>
/// Limites dos filtros "de"/"ate" por data: o período cobre os dias inteiros em UTC.
/// </summary>
public static class PeriodoUtc
{
    public static DateTime? InicioDoDia(DateTime? data) =>
        data is { } valor ? DateTime.SpecifyKind(valor.Date, DateTimeKind.Utc) : null;

    public static DateTime? FimExclusivoDoDia(DateTime? data) =>
        InicioDoDia(data)?.AddDays(1);
}
