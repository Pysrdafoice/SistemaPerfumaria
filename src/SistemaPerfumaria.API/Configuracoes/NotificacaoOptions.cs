namespace SistemaPerfumaria.API.Configuracoes;

/// <summary>
/// Verificação automática das notificações (seção "Notificacoes" do appsettings ou variáveis de ambiente:
/// Notificacoes__Habilitado, Notificacoes__IntervaloMinutos, Notificacoes__EmailHabilitado,
/// Notificacoes__HorarioEnvio).
/// </summary>
public sealed class NotificacaoOptions
{
    public const string Secao = "Notificacoes";
    public const int IntervaloMaximoMinutos = 24 * 60;

    public bool Habilitado { get; set; } = true;
    public int IntervaloMinutos { get; set; } = 15;

    /// <summary>Resumo diário por e-mail. Desligado até alguém ligar, porque envia mensagens de verdade.</summary>
    public bool EmailHabilitado { get; set; }

    /// <summary>A partir de que horas, no horário da Bahia, o resumo do dia pode sair.</summary>
    public TimeOnly HorarioEnvio { get; set; } = new(8, 0);

    public bool IntervaloValido => IntervaloMinutos is >= 1 and <= IntervaloMaximoMinutos;
}
