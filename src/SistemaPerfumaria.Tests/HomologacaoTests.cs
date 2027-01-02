using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DadosDeTeste;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Regras;
using SistemaPerfumaria.API.Servicos;

namespace SistemaPerfumaria.Tests;

/// <summary>A API com o e-mail simulado dela mesma, como roda na homologação.</summary>
public class AmbienteSimulado : AmbienteDeTeste
{
    public const string SegredoHomologacao = "segredo-da-homologacao-somente-de-teste";
    public const string SegredoAgendador = "segredo-do-agendador-somente-de-teste-1";
    public const string SegredoWebhook = "segredo-do-webhook-somente-de-teste-123";

    protected override bool UsarEmailFalso => false;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseSetting("Homologacao:Segredo", SegredoHomologacao);
        builder.UseSetting("Notificacoes:SegredoAgendador", SegredoAgendador);
        builder.UseSetting("Email:SegredoWebhook", SegredoWebhook);
    }
}

public class HomologacaoTests : IClassFixture<AmbienteSimulado>
{
    private readonly AmbienteSimulado _api;

    public HomologacaoTests(AmbienteSimulado api) => _api = api;

    private WebApplicationFactory<Program> Com(string ambiente, params (string Chave, string Valor)[] ajustes) =>
        _api.WithWebHostBuilder(b =>
        {
            b.UseEnvironment(ambiente);
            foreach (var (chave, valor) in ajustes)
                b.UseSetting(chave, valor);
        });

    /// <summary>Cada chamada sai de um "IP" diferente, para o limite por IP não misturar os testes.</summary>
    private static async Task<(HttpStatusCode Status, JsonElement Corpo)> ChamarAsync(
        WebApplicationFactory<Program> api, HttpMethod metodo, string rota, object? corpo = null,
        string? cabecalho = null, string? segredo = null)
    {
        var pedido = new HttpRequestMessage(metodo, $"/api/{rota}");
        if (corpo is not null)
            pedido.Content = JsonContent.Create(corpo);
        pedido.Headers.Add("CF-Connecting-IP", Guid.NewGuid().ToString());
        if (cabecalho is not null)
            pedido.Headers.Add(cabecalho, segredo);
        var resposta = await api.CreateClient().SendAsync(pedido);
        var texto = await resposta.Content.ReadAsStringAsync();
        return (resposta.StatusCode, texto.StartsWith('{') || texto.StartsWith('[')
            ? JsonSerializer.Deserialize<JsonElement>(texto) : default);
    }

    private static Task<(HttpStatusCode Status, JsonElement Corpo)> HomologarAsync(
        WebApplicationFactory<Program> api, HttpMethod metodo, string rota, object? corpo = null) =>
        ChamarAsync(api, metodo, $"homologacao/{rota}", corpo, "X-Homologacao-Segredo", AmbienteSimulado.SegredoHomologacao);

    private async Task<JsonElement> ResumoAsync(string? horarioBrasilia, WebApplicationFactory<Program>? api = null)
    {
        var (status, corpo) = await HomologarAsync(api ?? _api, HttpMethod.Post, "resumo-diario", new { horarioBrasilia });
        Assert.Equal(HttpStatusCode.OK, status);
        return corpo;
    }

    private async Task<Usuario> ComEstoqueBaixoAsync()
    {
        var u = await _api.NovoUsuarioAsync();
        await using var contexto = _api.CriarContexto(u.Id);
        contexto.Add(new Produto { Nome = "Kaiak", QuantidadeEstoque = 1 });
        await contexto.SaveChangesAsync();
        return u;
    }

    private async Task<List<EnvioEmail>> EnviosAsync(Usuario u)
    {
        await using var contexto = _api.CriarContexto(u.Id);
        return await contexto.EnviosEmail.AsNoTracking().OrderBy(e => e.DataReferencia).ToListAsync();
    }

    private static DateOnly Dia(int distancia) => HorarioBrasil.Hoje(DateTime.UtcNow).AddDays(distancia);

    private static object Cadastro(string email) => new
    {
        nome = email.Split('@')[0], email, senha = AmbienteDeTeste.Senha,
        aceitouPolitica = true, versaoPolitica = PoliticaPrivacidade.VersaoAtual
    };

    // ---- Modo simulado ----

    [Fact]
    public async Task Cadastro_completo_com_o_email_simulado_sem_token_no_log()
    {
        var log = new RegistroDeLog();
        using var api = _api.WithWebHostBuilder(b => b.ConfigureLogging(l => l.AddProvider(log).SetMinimumLevel(LogLevel.Trace)));
        var email = $"{Guid.NewGuid():N}@teste.local";

        var (status, corpo) = await ChamarAsync(api, HttpMethod.Post, "Auth/cadastrar", Cadastro(email));
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.True(corpo.GetProperty("emailEnviado").GetBoolean());

        var (_, caixa) = await HomologarAsync(api, HttpMethod.Get, $"emails?para={email}");
        var mensagem = Assert.Single(caixa.EnumerateArray());
        Assert.Equal((int)StatusEnvioEmail.Simulado, mensagem.GetProperty("resultado").GetInt32());
        Assert.Contains("confirmar-email#token=", mensagem.GetProperty("html").GetString());
        var token = Regex.Match(mensagem.GetProperty("texto").GetString()!, "#token=([A-Za-z0-9_-]+)").Groups[1].Value;

        var login = new { email, senha = AmbienteDeTeste.Senha };
        Assert.Equal(HttpStatusCode.Forbidden, (await ChamarAsync(api, HttpMethod.Post, "Auth/login", login)).Status);
        Assert.Equal(HttpStatusCode.OK, (await ChamarAsync(api, HttpMethod.Post, "Auth/confirmar-email", new { token })).Status);
        Assert.Equal(HttpStatusCode.OK, (await ChamarAsync(api, HttpMethod.Post, "Auth/login", login)).Status);

        Assert.Contains("simulado", log.Texto, StringComparison.OrdinalIgnoreCase);
        foreach (var segredo in new[] { token, email, AmbienteDeTeste.Senha, AmbienteSimulado.SegredoHomologacao })
            Assert.DoesNotContain(segredo, log.Texto);
    }

    [Fact]
    public async Task Falha_simulada_aparece_como_falha_e_permite_nova_tentativa()
    {
        var u = await ComEstoqueBaixoAsync();
        using var api = Com("Testing", ("Email:ResultadoSimulado", "FalhaTemporaria"));

        var (_, corpo) = await ChamarAsync(api, HttpMethod.Post, "Auth/cadastrar", Cadastro($"{Guid.NewGuid():N}@teste.local"));
        Assert.False(corpo.GetProperty("emailEnviado").GetBoolean());

        // Uma falha temporária encerra a execução, então só a primeira conta é tentada a cada vez.
        for (var i = 0; (await EnviosAsync(u)).Count == 0 && i < 50; i++)
            await ResumoAsync($"{Dia(20):yyyy-MM-dd}T08:05", api);
        var envio = Assert.Single(await EnviosAsync(u));
        Assert.Equal(StatusEnvioEmail.FalhaTemporaria, envio.Status);
        Assert.NotNull(envio.ProximaTentativaEm);
        Assert.Null(envio.EnviadoEm);
    }

    [Fact]
    public async Task Caixa_simulada_guarda_so_as_ultimas_mensagens()
    {
        var caixa = new CaixaSimulada();
        var servico = new EmailSimulado(new EmailConfiguracao(), caixa, TimeProvider.System, NullLogger<EmailSimulado>.Instance);
        for (var i = 1; i <= 120; i++)
            Assert.True(await servico.EnviarAsync("a@teste.local", $"Assunto {i}", "x"));
        Assert.Equal(100, caixa.Listar(null).Count);
        Assert.Equal("Assunto 120", caixa.Listar("A@TESTE.LOCAL")[0].Assunto);
        Assert.Empty(caixa.Listar("outra@teste.local"));
    }

    // ---- Envio real controlado ----

    [Fact]
    public async Task Envio_controlado_so_alcanca_a_lista_autorizada()
    {
        var brevo = new EmailFalso();
        var servico = new EmailHomologacao(brevo,
            new EmailConfiguracao { DestinatariosAutorizados = ["Eu@Teste.local"] }, NullLogger<EmailHomologacao>.Instance);

        foreach (var proibido in new[] { "cliente@real.com", "outro+eu@teste.local", "eu@teste.local.evil.com", "eu@teste.local,cliente@real.com", "" })
        {
            var resultado = await servico.EnviarHtmlAsync(new MensagemEmail(proibido, "a", "h", "t"));
            Assert.Equal(StatusEnvioEmail.Ignorado, resultado.Status);
            Assert.False(resultado.Aceito);
            Assert.False(await servico.EnviarAsync(proibido, "a", "t"));
        }
        Assert.Empty(brevo.Resumos);
        Assert.Empty(brevo.Enviados);

        Assert.Equal(StatusEnvioEmail.Enviado, (await servico.EnviarHtmlAsync(new MensagemEmail("eu@teste.local", "a", "h", "t"))).Status);
        Assert.True(await servico.EnviarAsync("EU@teste.local", "a", "t"));
    }

    [Fact]
    public async Task Cada_modo_usa_o_servico_certo_e_destinatario_fora_da_lista_fica_ignorado()
    {
        static Type Servico(WebApplicationFactory<Program> api)
        {
            using var escopo = api.Services.CreateScope();
            return escopo.ServiceProvider.GetRequiredService<IEmailServico>().GetType();
        }

        Assert.Equal(typeof(EmailSimulado), Servico(_api));
        using var producao = Com("Production");
        Assert.Equal(typeof(EmailSmtpServico), Servico(producao));

        using var controlado = Com("Staging", ("Email:Modo", "Homologacao"), ("Email:ChaveApiBrevo", "chave-falsa"),
            ("Email:Remetente", "loja@teste.local"), ("Email:DestinatariosAutorizados:0", "ninguem@teste.local"));
        Assert.Equal(typeof(EmailHomologacao), Servico(controlado));

        var u = await ComEstoqueBaixoAsync();
        var resultado = await ResumoAsync($"{Dia(40):yyyy-MM-dd}T08:05", controlado);
        Assert.Equal(0, resultado.GetProperty("enviados").GetInt32());
        Assert.Equal(0, resultado.GetProperty("naoEnviados").GetInt32());
        Assert.True(resultado.GetProperty("ignorados").GetInt32() >= 1);
        Assert.Equal(StatusEnvioEmail.Ignorado, Assert.Single(await EnviosAsync(u)).Status);
    }

    [Theory]
    [InlineData("Testing", "Real")]
    [InlineData("Staging", "Real")]
    [InlineData("Production", "Simulado")]
    [InlineData("Producao", "Simulado")]
    public void Combinacao_perigosa_impede_a_inicializacao(string ambiente, string modo)
    {
        using var api = Com(ambiente, ("Email:Modo", modo));
        Assert.ThrowsAny<Exception>(() => api.CreateClient());
    }

    [Fact]
    public void Ambiente_de_teste_nao_inicia_com_banco_remoto()
    {
        using var api = Com("Staging", ("ConnectionStrings:ConexaoPadrao", "Host=banco.invalid;Database=x;Username=u;Password=senha-do-banco"));
        var erro = Assert.ThrowsAny<Exception>(() => api.CreateClient());
        Assert.Contains("BancoRemotoAutorizado", erro.ToString());
        Assert.DoesNotContain("senha-do-banco", erro.ToString());
    }

    // ---- Execução manual ----

    [Fact]
    public async Task Execucao_manual_simula_08_04_08_05_08_06_atraso_e_mudanca_de_dia()
    {
        var u = await ComEstoqueBaixoAsync();
        var (hoje, amanha) = ($"{Dia(1):yyyy-MM-dd}", $"{Dia(2):yyyy-MM-dd}");

        Assert.Equal(0, (await ResumoAsync($"{hoje}T08:04")).GetProperty("simulados").GetInt32());
        Assert.Empty(await EnviosAsync(u));

        var as0805 = await ResumoAsync($"{hoje}T08:05");
        Assert.Equal($"{Dia(1):dd'/'MM'/'yyyy} 08:05", as0805.GetProperty("horarioBrasilia").GetString());
        Assert.True(as0805.GetProperty("simulados").GetInt32() >= 1);
        Assert.Equal(0, as0805.GetProperty("enviados").GetInt32());

        foreach (var depois in new[] { "08:06", "14:30", "23:59" })
            Assert.Equal(0, (await ResumoAsync($"{hoje}T{depois}")).GetProperty("simulados").GetInt32());

        // Outro processo, com a memória vazia: o controle está no banco.
        using (var reiniciada = Com("Testing"))
            Assert.Equal(0, (await ResumoAsync($"{hoje}T09:00", reiniciada)).GetProperty("simulados").GetInt32());

        // Dia seguinte, com atraso.
        await ResumoAsync($"{amanha}T10:40");

        var envios = await EnviosAsync(u);
        Assert.Equal(new[] { Dia(1), Dia(2) }, envios.Select(e => e.DataReferencia));
        Assert.All(envios, e =>
        {
            Assert.Equal(StatusEnvioEmail.Simulado, e.Status);
            Assert.Null(e.EnviadoEm);
            Assert.Null(e.EntregueEm);
        });

        // A simulação vale só para aquela execução.
        var relogio = _api.Services.GetRequiredService<TimeProvider>().GetUtcNow();
        Assert.InRange(relogio, DateTimeOffset.UtcNow.AddMinutes(-1), DateTimeOffset.UtcNow.AddMinutes(1));
    }

    [Fact]
    public async Task Execucoes_manuais_simultaneas_nao_duplicam()
    {
        var u = await ComEstoqueBaixoAsync();
        await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => ResumoAsync($"{Dia(5):yyyy-MM-dd}T08:05")));
        Assert.Equal(1, Assert.Single(await EnviosAsync(u)).Tentativas);
        var (_, caixa) = await HomologarAsync(_api, HttpMethod.Get, $"emails?para={u.Email}");
        Assert.Single(caixa.EnumerateArray());
    }

    [Theory]
    [InlineData("0001-01-01T00:00")]
    [InlineData("9999-12-31T23:59")]
    public async Task Horario_simulado_absurdo_e_recusado(string horarioBrasilia) =>
        Assert.Equal(HttpStatusCode.BadRequest,
            (await HomologarAsync(_api, HttpMethod.Post, "resumo-diario", new { horarioBrasilia })).Status);

    private static readonly (HttpMethod, string)[] RotasDeHomologacao =
        [(HttpMethod.Post, "homologacao/resumo-diario"), (HttpMethod.Get, "homologacao/emails")];

    [Fact]
    public async Task Ferramentas_de_homologacao_exigem_segredo_proprio_e_nao_existem_em_producao()
    {
        using var semSegredo = Com("Testing", ("Homologacao:Segredo", ""));
        using var producao = Com("Production");
        foreach (var (metodo, rota) in RotasDeHomologacao)
        {
            foreach (var errado in new[] { "", "errado", AmbienteSimulado.SegredoAgendador })
                Assert.Equal(HttpStatusCode.Unauthorized,
                    (await ChamarAsync(_api, metodo, rota, null, "X-Homologacao-Segredo", errado)).Status);
            Assert.Equal(HttpStatusCode.Unauthorized, (await ChamarAsync(_api, metodo, rota)).Status);
            Assert.Equal(HttpStatusCode.Unauthorized,
                (await ChamarAsync(semSegredo, metodo, rota, null, "X-Homologacao-Segredo", AmbienteSimulado.SegredoHomologacao)).Status);

            // Em produção a rota não existe, nem com login e segredo certos.
            var logada = producao.CreateClient();
            logada.DefaultRequestHeaders.Authorization = _api.A.DefaultRequestHeaders.Authorization;
            logada.DefaultRequestHeaders.Add("X-Homologacao-Segredo", AmbienteSimulado.SegredoHomologacao);
            Assert.Equal(HttpStatusCode.NotFound, (await logada.SendAsync(new HttpRequestMessage(metodo, $"/api/{rota}"))).StatusCode);
        }
        Assert.Same(TimeProvider.System, producao.Services.GetRequiredService<TimeProvider>());
    }

    [Fact]
    public void Segredo_de_homologacao_curto_impede_a_inicializacao()
    {
        using var api = Com("Testing", ("Homologacao:Segredo", "curto"));
        Assert.ThrowsAny<Exception>(() => api.CreateClient());
    }

    // ---- Monitoramento ----

    private static Task<(HttpStatusCode Status, JsonElement Corpo)> ExecucoesAsync(WebApplicationFactory<Program> api, string? segredo) =>
        ChamarAsync(api, HttpMethod.Get, "agendador/execucoes", null, "X-Agendador-Segredo", segredo);

    [Fact]
    public async Task Cada_execucao_fica_registrada_com_totais_duracao_e_motivos()
    {
        await ComEstoqueBaixoAsync();
        await ResumoAsync($"{Dia(60):yyyy-MM-dd}T08:04");
        await ResumoAsync($"{Dia(60):yyyy-MM-dd}T08:05");
        using (var comFalha = Com("Testing", ("Email:ResultadoSimulado", "Falhou")))
            await ResumoAsync($"{Dia(61):yyyy-MM-dd}T08:05", comFalha);

        var (status, corpo) = await ExecucoesAsync(_api, AmbienteSimulado.SegredoAgendador);
        Assert.Equal(HttpStatusCode.OK, status);
        // A mais nova primeiro.
        var (falha, normal, cedo) = (corpo[0], corpo[1], corpo[2]);

        Assert.NotEqual(falha.GetProperty("id").GetInt32(), normal.GetProperty("id").GetInt32());
        Assert.Equal($"{Dia(60):yyyy-MM-dd}", normal.GetProperty("dataReferencia").GetString());
        Assert.Equal((int)OrigemExecucao.Manual, normal.GetProperty("origem").GetInt32());
        Assert.EndsWith("08:05", normal.GetProperty("inicioBrasilia").GetString()![..16]);
        Assert.EndsWith("Z", normal.GetProperty("inicioEm").GetString());
        Assert.True(normal.GetProperty("duracaoMs").GetInt64() > 0);
        var (usuarios, simulados, ignorados) = (normal.GetProperty("usuarios").GetInt32(),
            normal.GetProperty("simulados").GetInt32(), normal.GetProperty("ignorados").GetInt32());
        Assert.True(simulados >= 1);
        Assert.Equal(usuarios, simulados + ignorados);
        Assert.Equal(0, normal.GetProperty("enviados").GetInt32());

        Assert.Equal(0, cedo.GetProperty("usuarios").GetInt32());
        Assert.Contains("horário", cedo.GetProperty("motivos").GetString());

        Assert.True(falha.GetProperty("falhas").GetInt32() >= 1);
        Assert.Contains("simulada", falha.GetProperty("motivos").GetString());
        Assert.DoesNotContain("@", falha.ToString());

        foreach (var errado in new[] { null, "", AmbienteSimulado.SegredoHomologacao })
            Assert.Equal(HttpStatusCode.Unauthorized, (await ExecucoesAsync(_api, errado)).Status);
    }

    [Fact]
    public async Task Verificacao_automatica_so_registra_quando_tenta_enviar()
    {
        async Task<int> Automaticas()
        {
            await using (var escopo = _api.Services.CreateAsyncScope())
                await escopo.ServiceProvider.GetRequiredService<IProcessadorNotificacaoServico>().EnviarResumosAsync();
            return int.Parse((await _api.ConsultarAsync("SELECT count(*) FROM execucoes_resumo WHERE \"Origem\" = 1"))[0][0]);
        }
        // Depois do horário ou não, a segunda passada nunca tem o que enviar.
        await Automaticas();
        Assert.Equal(await Automaticas(), await Automaticas());
    }

    // ---- Entrega confirmada pelo Brevo ----

    private Task<(HttpStatusCode Status, JsonElement Corpo)> WebhookAsync(string evento, string identificador, string? segredo) =>
        ChamarAsync(_api, HttpMethod.Post, "webhooks/brevo",
            new Dictionary<string, object> { ["event"] = evento, ["message-id"] = identificador, ["email"] = "x@teste.local", ["id"] = 1 },
            "X-Webhook-Segredo", segredo);

    [Theory]
    [InlineData("delivered", StatusEnvioEmail.Entregue)]
    [InlineData("hard_bounce", StatusEnvioEmail.Falhou)]
    [InlineData("blocked", StatusEnvioEmail.Falhou)]
    [InlineData("invalid_email", StatusEnvioEmail.Falhou)]
    [InlineData("opened", StatusEnvioEmail.Enviado)]
    public async Task Aceito_so_vira_entregue_ou_falha_quando_o_Brevo_avisa(string evento, StatusEnvioEmail esperado)
    {
        var (u, outra) = (await _api.NovoUsuarioAsync(), await _api.NovoUsuarioAsync());
        var (id, idOutra) = ($"{Guid.NewGuid():N}@relay", $"{Guid.NewGuid():N}@relay");
        foreach (var (dono, identificador) in new[] { (u, id), (outra, idOutra) })
        {
            await using var contexto = _api.CriarContexto(dono.Id);
            contexto.Add(new EnvioEmail
            {
                Tipo = TipoEmail.ResumoDiario, DataReferencia = Dia(0), Status = StatusEnvioEmail.Enviado, Tentativas = 1,
                UltimaTentativaEm = DateTime.UtcNow, EnviadoEm = DateTime.UtcNow, IdentificadorProvedor = $"<{identificador}>"
            });
            await contexto.SaveChangesAsync();
        }

        foreach (var errado in new[] { null, "", "errado", AmbienteSimulado.SegredoAgendador })
            Assert.Equal(HttpStatusCode.Unauthorized, (await WebhookAsync(evento, id, errado)).Status);
        Assert.Equal(StatusEnvioEmail.Enviado, Assert.Single(await EnviosAsync(u)).Status);

        Assert.Equal(HttpStatusCode.NoContent, (await WebhookAsync(evento, id, AmbienteSimulado.SegredoWebhook)).Status);
        var envio = Assert.Single(await EnviosAsync(u));
        Assert.Equal(esperado, envio.Status);
        Assert.Equal(esperado == StatusEnvioEmail.Entregue, envio.EntregueEm is not null);
        Assert.Equal(esperado == StatusEnvioEmail.Falhou ? $"O Brevo informou: {evento}." : null, envio.Erro);
        Assert.Equal(StatusEnvioEmail.Enviado, Assert.Single(await EnviosAsync(outra)).Status);

        // Identificador que não é de um resumo, como o de uma recuperação de senha.
        Assert.Equal(HttpStatusCode.NoContent, (await WebhookAsync(evento, "desconhecido", AmbienteSimulado.SegredoWebhook)).Status);
    }

    // ---- Dados fictícios ----

    [Fact]
    public async Task Dados_ficticios_cobrem_os_cenarios_e_limpar_remove_so_eles()
    {
        const string senha = "senha-ficticia-123";
        async Task<string> Contar(string sql) => (await _api.ConsultarAsync(sql))[0][0];
        const string deFora = "SELECT (SELECT count(*) FROM \"Usuarios\" WHERE \"Email\" NOT LIKE '%@homologacao.test') || '/' || " +
            "(SELECT count(*) FROM produtos p JOIN \"Usuarios\" u ON u.\"Id\" = p.\"UsuarioId\" WHERE u.\"Email\" NOT LIKE '%@homologacao.test')";
        var antes = await Contar(deFora);

        // Duas vezes: popular de novo refaz as datas, sem duplicar.
        await DadosDeTesteSemeador.PopularAsync(_api.Services, senha);
        await DadosDeTesteSemeador.PopularAsync(_api.Services, senha);
        Assert.Equal("5", await Contar("SELECT count(*) FROM \"Usuarios\" WHERE \"Email\" LIKE '%@homologacao.test'"));

        async Task<HttpStatusCode> Entrar(string conta) => (await ChamarAsync(_api, HttpMethod.Post, "Auth/login",
            new { email = conta + DadosDeTesteSemeador.Dominio, senha })).Status;
        Assert.Equal(HttpStatusCode.OK, await Entrar("verificada"));
        Assert.Equal(HttpStatusCode.Forbidden, await Entrar("nao-verificada"));

        await ResumoAsync($"{Dia(0):yyyy-MM-dd}T08:05");
        async Task<List<string>> Emails(string conta) =>
            (await HomologarAsync(_api, HttpMethod.Get, $"emails?para={conta}{DadosDeTesteSemeador.Dominio}"))
                .Corpo.EnumerateArray().Select(e => e.GetProperty("texto").GetString()!).ToList();

        var completo = Assert.Single(await Emails("verificada"));
        foreach (var trecho in new[] { "Boleto vencido", "Boleto a vencer", "Perfume Estoque Baixo", "Perfume Sem Estoque",
            "Cliente Vencido", "Cliente Próximo", "Cliente Aniversariante" })
            Assert.Contains(trecho, completo);
        foreach (var trecho in new[] { "Boleto pago", "Perfume Estoque Normal", "Cliente Em Dia", "Conta-2" })
            Assert.DoesNotContain(trecho, completo);

        Assert.Contains("Conta-2", Assert.Single(await Emails("notificacoes-ligadas")));
        foreach (var conta in new[] { "nao-verificada", "notificacoes-desligadas", "sem-pendencias" })
            Assert.Empty(await Emails(conta));

        // O histórico da própria conta também é apagado, sem tocar nas outras.
        Assert.Equal(5, await DadosDeTesteSemeador.LimparAsync(_api.Services));
        Assert.Equal("0", await Contar("SELECT count(*) FROM \"Usuarios\" WHERE \"Email\" LIKE '%@homologacao.test'"));
        Assert.Equal(antes, await Contar(deFora));
    }

    [Fact]
    public async Task Dados_ficticios_sao_recusados_em_producao_e_sem_senha()
    {
        using var producao = Com("Production");
        await Assert.ThrowsAsync<InvalidOperationException>(() => DadosDeTesteSemeador.PopularAsync(producao.Services, "senha-ficticia-123"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => DadosDeTesteSemeador.LimparAsync(producao.Services));
        await Assert.ThrowsAsync<InvalidOperationException>(() => DadosDeTesteSemeador.PopularAsync(_api.Services, "curta"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => DadosDeTesteSemeador.PopularAsync(_api.Services, null));
    }
}
