using System.Text.Json.Serialization;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.DTOs;

/// <summary>Resposta ao agendador externo e à execução manual. Traz só totais, sem dados das contas.</summary>
/// <param name="Enviados">Aceitos pelo Brevo, ainda sem confirmação de entrega.</param>
public record ResultadoAgendadorDto(
    string HorarioBrasilia, bool EnvioLigado, int Enviados, int NaoEnviados, int Simulados, int Ignorados)
{
    public static ResultadoAgendadorDto De(ResultadoResumos resultado, NotificacaoOptions opcoes, DateTime instanteUtc) =>
        new(opcoes.TextoLocal(instanteUtc, "dd/MM/yyyy HH:mm"), opcoes.EmailHabilitado,
            resultado.Enviados, resultado.NaoEnviados, resultado.Simulados, resultado.Ignorados);
}

/// <param name="HorarioBrasilia">Data e hora a simular, no horário de Brasília (ex.: 2027-06-15T08:05).</param>
public record ExecucaoManualDto(DateTime? HorarioBrasilia);

/// <summary>Uma execução do resumo diário. InicioEm e FimEm em UTC; InicioBrasilia e FimBrasilia prontos para ler.</summary>
public record ExecucaoResumoDto(
    int Id, OrigemExecucao Origem, DateOnly DataReferencia, DateTime InicioEm, DateTime FimEm,
    string InicioBrasilia, string FimBrasilia, long DuracaoMs,
    int Usuarios, int Enviados, int Simulados, int Falhas, int Ignorados, string? Motivos)
{
    public static ExecucaoResumoDto De(ExecucaoResumo e, NotificacaoOptions opcoes) => new(
        e.Id, e.Origem, e.DataReferencia, e.InicioEm, e.FimEm,
        opcoes.TextoLocal(e.InicioEm, "dd/MM/yyyy HH:mm:ss"), opcoes.TextoLocal(e.FimEm, "dd/MM/yyyy HH:mm:ss"),
        (long)(e.FimEm - e.InicioEm).TotalMilliseconds,
        e.Usuarios, e.Enviados, e.Simulados, e.Falhas, e.Ignorados, e.Motivos);
}

/// <summary>Só os campos usados do aviso do Brevo. O endereço do destinatário também vem, mas é descartado.</summary>
public record EventoBrevoDto(
    [property: JsonPropertyName("event")] string? Evento,
    [property: JsonPropertyName("message-id")] string? Identificador);

/// <summary>Situação dos resumos da conta. Os horários dos envios vão em UTC; a tela mostra em Brasília.</summary>
/// <param name="HorarioEnvio">Hora de Brasília a partir da qual o resumo sai (HH:mm).</param>
public record PainelResumoDto(bool EnvioLigado, string HorarioEnvio, IReadOnlyList<EnvioResumoDto> Envios);

/// <param name="DataReferencia">Dia do resumo, no horário de Brasília.</param>
public record EnvioResumoDto(
    DateOnly DataReferencia, StatusEnvioEmail Status, int Tentativas,
    DateTime UltimaTentativaEm, DateTime? ProximaTentativaEm, DateTime? EnviadoEm, DateTime? EntregueEm);
