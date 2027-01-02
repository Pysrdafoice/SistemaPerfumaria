using System.Globalization;

namespace SistemaPerfumaria.API.Configuracoes;

/// <summary>
/// Verificação automática das notificações (seção "Notificacoes" do appsettings ou variáveis de ambiente:
/// Notificacoes__Habilitado, Notificacoes__IntervaloMinutos, Notificacoes__EmailHabilitado,
/// Notificacoes__HorarioEnvio, Notificacoes__FusoHorario, Notificacoes__SegredoAgendador).
/// </summary>
public sealed class NotificacaoOptions
{
    public const string Secao = "Notificacoes";
    public const int IntervaloMaximoMinutos = 24 * 60;

    public bool Habilitado { get; set; } = true;
    public int IntervaloMinutos { get; set; } = 15;

    /// <summary>Resumo diário por e-mail. Se a mensagem sai de verdade depende de Email:Modo.</summary>
    public bool EmailHabilitado { get; set; }

    /// <summary>A partir de que horas, em <see cref="FusoHorario"/>, o resumo do dia pode sair.</summary>
    public TimeOnly HorarioEnvio { get; set; } = new(8, 5);

    /// <summary>Fuso do horário de envio e do "dia" das notificações. O relógio do servidor não é usado.</summary>
    public string FusoHorario { get; set; } = "America/Sao_Paulo";

    /// <summary>Segredo exclusivo do agendador externo. Vazio deixa o endpoint dele fechado.</summary>
    public string SegredoAgendador { get; set; } = string.Empty;

    public bool IntervaloValido => IntervaloMinutos is >= 1 and <= IntervaloMaximoMinutos;
    public bool FusoValido => TimeZoneInfo.TryFindSystemTimeZoneById(FusoHorario, out _);
    public bool SegredoValido => Segredo.Valido(SegredoAgendador);

    private TimeZoneInfo Fuso => TimeZoneInfo.FindSystemTimeZoneById(FusoHorario);

    public DateOnly DataLocal(DateTime instanteUtc) => DateOnly.FromDateTime(ParaLocal(instanteUtc));

    public TimeOnly HoraLocal(DateTime instanteUtc) => TimeOnly.FromDateTime(ParaLocal(instanteUtc));

    public string TextoLocal(DateTime instanteUtc, string formato) =>
        ParaLocal(instanteUtc).ToString(formato, CultureInfo.InvariantCulture);

    /// <summary>Próxima vez, depois do instante informado, em que o relógio local marca o horário de envio.</summary>
    public DateTime ProximoEnvioUtc(DateTime agoraUtc)
    {
        var hoje = ParaUtc(DataLocal(agoraUtc).ToDateTime(HorarioEnvio));
        return hoje > agoraUtc ? hoje : ParaUtc(DataLocal(agoraUtc).AddDays(1).ToDateTime(HorarioEnvio));
    }

    private DateTime ParaLocal(DateTime instanteUtc) => TimeZoneInfo.ConvertTimeFromUtc(instanteUtc, Fuso);

    /// <summary>Instante UTC de uma data e hora lida no relógio local.</summary>
    public DateTime ParaUtc(DateTime local) =>
        TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), Fuso);
}
