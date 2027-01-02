using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.Tests;

/// <summary>Regras que separam um ambiente do outro, sem banco.</summary>
public class AmbientesTests
{
    private const string Local = "Host=localhost;Database=perfumaria_homologacao;Username=postgres;Password=segredo-do-banco";
    private const string Remoto = "Host=pooler.supabase.com;Database=perfumaria_homologacao;Username=api.projeto1;Password=segredo-do-banco";
    private const string Autorizado = "api.projeto1@pooler.supabase.com";

    private static IHostEnvironment Ambiente(string nome) => new HostingEnvironment { EnvironmentName = nome };

    [Theory]
    [InlineData("Development", true)]
    [InlineData("Testing", true)]
    [InlineData("Staging", true)]
    [InlineData("Production", false)]
    [InlineData("Homolog", false)]
    public void Ferramentas_de_teste_so_existem_nos_ambientes_da_lista(string nome, bool permite) =>
        Assert.Equal(permite, Ambiente(nome).PermiteFerramentasDeTeste());

    [Fact]
    public void Nome_de_ambiente_desconhecido_e_recusado()
    {
        foreach (var nome in new[] { "Development", "Testing", "Staging", "Production" })
            Ambientes.Validar(Ambiente(nome));
        Assert.Throws<InvalidOperationException>(() => Ambientes.Validar(Ambiente("Producao")));
    }

    [Theory]
    [InlineData("Development", Local, null, true)]
    [InlineData("Testing", Local, null, true)]
    [InlineData("Staging", Remoto, Autorizado, true)]
    [InlineData("Development", Remoto, Autorizado, true)]
    [InlineData("Production", Remoto, null, true)]
    [InlineData("Development", Remoto, null, false)]
    [InlineData("Staging", Remoto, null, false)]
    // O pooler do Supabase é o mesmo para vários projetos: o usuário também precisa bater.
    [InlineData("Staging", Remoto, "api.projeto2@pooler.supabase.com", false)]
    [InlineData("Staging", Remoto, "pooler.supabase.com", false)]
    [InlineData("Testing", Remoto, Autorizado, false)]
    [InlineData("Development", "Host=localhost,pooler.supabase.com;Database=x;Username=u", null, false)]
    public void Banco_remoto_fora_de_producao_exige_autorizacao(string ambiente, string conexao, string? autorizado, bool aceita)
    {
        var erro = Record.Exception(() => BancoDoAmbiente.Conferir(Ambiente(ambiente), conexao, autorizado));
        Assert.Equal(aceita, erro is null);
        if (erro is not null)
            Assert.DoesNotContain("segredo-do-banco", Assert.IsType<InvalidOperationException>(erro).Message);
    }

    [Theory]
    [InlineData("Testing", Local, true)]
    [InlineData("Development", "Host=127.0.0.1;Database=perfumaria_teste_1;Username=u", true)]
    [InlineData("Production", Local, false)]
    [InlineData("Homolog", Local, false)]
    [InlineData("Staging", Remoto, false)]
    [InlineData("Development", "Host=localhost;Database=sistema_perfumaria;Username=u", false)]
    [InlineData("Development", "Host=localhost;Database=postgres;Username=u", false)]
    [InlineData("Development", "Host=localhost;Username=u", false)]
    public void So_recria_banco_local_com_nome_de_teste(string ambiente, string conexao, bool aceita) =>
        Assert.Equal(aceita, Record.Exception(() => BancoDoAmbiente.ConferirRecriacao(Ambiente(ambiente), conexao)) is null);

    private static EmailConfiguracao Email(ModoEmail modo, params string[] lista) => new()
    {
        Modo = modo, DestinatariosAutorizados = lista, ChaveApiBrevo = "chave-falsa", Remetente = "loja@teste.local"
    };

    [Theory]
    [InlineData("Production", ModoEmail.Real, true)]
    [InlineData("Production", ModoEmail.Simulado, false)]
    [InlineData("Production", ModoEmail.Homologacao, false)]
    [InlineData("Staging", ModoEmail.Simulado, true)]
    [InlineData("Staging", ModoEmail.Homologacao, true)]
    [InlineData("Staging", ModoEmail.Real, false)]
    [InlineData("Development", ModoEmail.Homologacao, true)]
    [InlineData("Development", ModoEmail.Real, false)]
    [InlineData("Testing", ModoEmail.Simulado, true)]
    [InlineData("Testing", ModoEmail.Homologacao, false)]
    [InlineData("Testing", ModoEmail.Real, false)]
    public void Modo_de_email_depende_do_ambiente(string ambiente, ModoEmail modo, bool aceita) =>
        Assert.Equal(aceita, Record.Exception(() => Email(modo, "eu@teste.local").Validar(Ambiente(ambiente))) is null);

    [Fact]
    public void Envio_real_controlado_exige_lista_chave_e_remetente_e_resultado_simulado_valido()
    {
        var staging = Ambiente("Staging");
        Assert.Equal(ModoEmail.Simulado, new EmailConfiguracao().Modo);
        foreach (var invalida in new[]
        {
            Email(ModoEmail.Homologacao),
            Email(ModoEmail.Homologacao, ""),
            Email(ModoEmail.Homologacao, "*@teste.local"),
            Email(ModoEmail.Homologacao, "nao-e-email"),
            new EmailConfiguracao { Modo = ModoEmail.Homologacao, DestinatariosAutorizados = ["eu@teste.local"], Remetente = "a@b.c" },
            new EmailConfiguracao { Modo = ModoEmail.Homologacao, DestinatariosAutorizados = ["eu@teste.local"], ChaveApiBrevo = "x" },
            new EmailConfiguracao { ResultadoSimulado = StatusEnvioEmail.Enviado },
            new EmailConfiguracao { SegredoWebhook = "curto" }
        })
            Assert.Throws<InvalidOperationException>(() => invalida.Validar(staging));
    }

    private static IConfigurationRoot Ler(string ambiente) => new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json")
        .AddJsonFile($"appsettings.{ambiente}.json")
        .Build();

    [Theory]
    [InlineData("Development", ModoEmail.Simulado)]
    [InlineData("Testing", ModoEmail.Simulado)]
    [InlineData("Staging", ModoEmail.Simulado)]
    [InlineData("Production", ModoEmail.Real)]
    public void Cada_appsettings_traz_o_modo_certo_e_nenhum_segredo(string ambiente, ModoEmail modo)
    {
        var configuracao = Ler(ambiente);
        var email = configuracao.GetSection("Email").Get<EmailConfiguracao>()!;
        Assert.Equal(modo, email.Modo);
        email.Validar(Ambiente(ambiente));

        foreach (var chave in new[]
        {
            "ConnectionStrings:ConexaoPadrao", "Jwt:Key", "Email:ChaveApiBrevo", "Email:Senha", "Email:SegredoWebhook",
            "Notificacoes:SegredoAgendador", "Homologacao:Segredo", "DadosDeTeste:Senha", "UsuariosIniciais:0:Senha"
        })
            Assert.True(string.IsNullOrEmpty(configuracao[chave]), chave);

        Assert.Equal("08:05", configuracao["Notificacoes:HorarioEnvio"]);
        Assert.Equal("America/Sao_Paulo", configuracao["Notificacoes:FusoHorario"]);
    }
}
