using Microsoft.Extensions.Configuration;
using SistemaPerfumaria.API.Configuracoes;

namespace SistemaPerfumaria.Tests;

/// <summary>Conversão entre UTC e o horário de Brasília, sem banco.</summary>
public class NotificacaoOptionsTests
{
    private static DateTime Utc(string instante) =>
        DateTime.Parse(instante, null, System.Globalization.DateTimeStyles.AdjustToUniversal);

    [Theory]
    [InlineData("2027-06-15T11:05:00Z", "2027-06-15", "08:05")]
    [InlineData("2027-06-15T02:59:00Z", "2027-06-14", "23:59")]
    [InlineData("2027-06-15T03:00:00Z", "2027-06-15", "00:00")]
    [InlineData("2027-01-01T01:00:00Z", "2026-12-31", "22:00")]
    public void Converte_UTC_para_Brasilia(string utc, string data, string hora)
    {
        var opcoes = new NotificacaoOptions();
        Assert.Equal(DateOnly.Parse(data), opcoes.DataLocal(Utc(utc)));
        Assert.Equal(TimeOnly.Parse(hora), opcoes.HoraLocal(Utc(utc)));
    }

    [Theory]
    [InlineData("2027-06-15T11:04:59Z", "2027-06-15T11:05:00Z")]
    [InlineData("2027-06-15T11:05:00Z", "2027-06-16T11:05:00Z")]
    // 22:00 do dia 15 em Brasília: o próximo é o do dia 16, que em UTC já começou.
    [InlineData("2027-06-16T01:00:00Z", "2027-06-16T11:05:00Z")]
    [InlineData("2026-12-31T23:00:00Z", "2027-01-01T11:05:00Z")]
    public void Proximo_envio_e_as_11_05_UTC(string agora, string esperado)
    {
        var proximo = new NotificacaoOptions().ProximoEnvioUtc(Utc(agora));
        Assert.Equal(Utc(esperado), proximo);
        Assert.Equal(DateTimeKind.Utc, proximo.Kind);
    }

    [Fact]
    public void Appsettings_traz_08_05_de_Brasilia_e_variaveis_de_ambiente_sobrescrevem()
    {
        var pasta = AppContext.BaseDirectory;
        const string prefixo = "TESTE_9_2_";
        NotificacaoOptions Ler() => new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(pasta, "appsettings.json"))
            .AddEnvironmentVariables(prefixo)
            .Build().GetSection(NotificacaoOptions.Secao).Get<NotificacaoOptions>()!;

        var padrao = Ler();
        Assert.True(padrao.EmailHabilitado);
        Assert.Equal(new TimeOnly(8, 5), padrao.HorarioEnvio);
        Assert.Equal("America/Sao_Paulo", padrao.FusoHorario);
        Assert.Empty(padrao.SegredoAgendador);

        var variaveis = new Dictionary<string, string>
        {
            ["EmailHabilitado"] = "false", ["HorarioEnvio"] = "09:30", ["FusoHorario"] = "America/Manaus"
        };
        try
        {
            foreach (var (nome, valor) in variaveis)
                Environment.SetEnvironmentVariable($"{prefixo}Notificacoes__{nome}", valor);
            var ajustado = Ler();
            Assert.False(ajustado.EmailHabilitado);
            Assert.Equal(new TimeOnly(9, 30), ajustado.HorarioEnvio);
            Assert.Equal(Utc("2027-06-15T13:30:00Z"), ajustado.ProximoEnvioUtc(Utc("2027-06-15T12:00:00Z")));
        }
        finally
        {
            foreach (var nome in variaveis.Keys)
                Environment.SetEnvironmentVariable($"{prefixo}Notificacoes__{nome}", null);
        }
    }
}
