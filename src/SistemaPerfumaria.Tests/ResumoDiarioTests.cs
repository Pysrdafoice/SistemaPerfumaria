using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Servicos;

namespace SistemaPerfumaria.Tests;

/// <summary>Resumo diário com a API real e o banco. Só o provedor de e-mail é falso.</summary>
public class ResumoDiarioTests : IClassFixture<AmbienteDeTeste>
{
    private static readonly DateOnly Hoje = new(2027, 6, 15);
    private static readonly ResultadoEnvioEmail Temporaria = new(StatusEnvioEmail.FalhaTemporaria, Erro: "O Brevo respondeu 503.");

    private readonly AmbienteDeTeste _api;
    private readonly EmailFalso _emails = new();
    private readonly RelogioFixo _relogio = new(NaLoja(Hoje, 9));

    public ResumoDiarioTests(AmbienteDeTeste api) => _api = api;

    private static DateTime NaLoja(DateOnly dia, int hora, int minuto = 0) =>
        dia.ToDateTime(new TimeOnly(hora, minuto), DateTimeKind.Utc).AddHours(3);

    private WebApplicationFactory<Program> Instancia(params (string Chave, string Valor)[] ajustes) =>
        _api.WithWebHostBuilder(b =>
        {
            // A configuração de produção, com o provedor trocado pelo falso logo abaixo.
            b.UseEnvironment("Production");
            b.UseSetting("Notificacoes:EmailHabilitado", "true");
            b.UseSetting("Notificacoes:HorarioEnvio", "08:00");
            b.UseSetting("Frontend:BaseUrl", "https://loja.teste/");
            b.UseSetting("Email:ChaveApiBrevo", "chave-falsa");
            b.UseSetting("Email:Remetente", "loja@teste.local");
            foreach (var (chave, valor) in ajustes)
                b.UseSetting(chave, valor);
            b.ConfigureServices(s =>
            {
                s.Replace(ServiceDescriptor.Singleton<IEmailServico>(_emails));
                s.Replace(ServiceDescriptor.Singleton<TimeProvider>(_relogio));
            });
        });

    private static async Task<ResultadoResumos> EnviarAsync(WebApplicationFactory<Program> api)
    {
        await using var escopo = api.Services.CreateAsyncScope();
        return await escopo.ServiceProvider.GetRequiredService<IProcessadorNotificacaoServico>().EnviarResumosAsync();
    }

    private async Task GravarAsync(Usuario u, params object[] registros)
    {
        await using var contexto = _api.CriarContexto(u.Id);
        contexto.AddRange(registros);
        await contexto.SaveChangesAsync();
    }

    private async Task<Usuario> ComEstoqueBaixoAsync(string produto = "Kaiak", string? email = null, bool ativo = true)
    {
        var u = await _api.NovoUsuarioAsync(ativo, email);
        await GravarAsync(u, new Produto { Nome = produto, QuantidadeEstoque = 1 });
        return u;
    }

    private async Task<EnvioEmail?> RegistroAsync(Usuario u)
    {
        await using var contexto = _api.CriarContexto(u.Id);
        return await contexto.EnviosEmail.AsNoTracking().SingleOrDefaultAsync(e => e.DataReferencia == Hoje);
    }

    private List<MensagemEmail> Para(Usuario u) => _emails.Resumos.Where(m => m.Para == u.Email).ToList();

    private void ResponderPara(Usuario u, Func<Task<ResultadoEnvioEmail>> resposta) =>
        _emails.Responder = m => m.Para == u.Email
            ? resposta()
            : Task.FromResult(new ResultadoEnvioEmail(StatusEnvioEmail.Enviado));

    [Fact]
    public async Task Envia_um_por_dia_a_partir_do_horario_mesmo_reiniciando_e_registra_o_historico()
    {
        var u = await ComEstoqueBaixoAsync();

        _relogio.Agora = NaLoja(Hoje, 7, 59);
        await using (var api = Instancia())
        {
            await EnviarAsync(api);
            Assert.Empty(Para(u));
            _relogio.Agora = NaLoja(Hoje, 8);
            await EnviarAsync(api);
            await EnviarAsync(api);
        }
        Assert.Single(Para(u));

        // Outro processo, mais tarde no mesmo dia: 23:59 da Bahia já é o dia seguinte em UTC.
        await using var reiniciada = Instancia();
        _relogio.Agora = NaLoja(Hoje, 23, 59);
        await EnviarAsync(reiniciada);
        Assert.Single(Para(u));

        var registro = (await RegistroAsync(u))!;
        Assert.Equal(StatusEnvioEmail.Enviado, registro.Status);
        Assert.Equal(TipoEmail.ResumoDiario, registro.Tipo);
        Assert.Equal(1, registro.Tentativas);
        Assert.Equal(NaLoja(Hoje, 8), registro.EnviadoEm);
        Assert.Equal("<id@brevo>", registro.IdentificadorProvedor);
        Assert.Null(registro.Erro);

        _relogio.Agora = NaLoja(Hoje.AddDays(1), 8);
        await EnviarAsync(reiniciada);
        Assert.Equal(2, Para(u).Count);
    }

    [Fact]
    public async Task Instancias_simultaneas_enviam_uma_vez_inclusive_ao_tentar_de_novo()
    {
        var u = await ComEstoqueBaixoAsync();
        await using var a = Instancia();
        await using var b = Instancia();
        // Envio demorado, para as execuções se cruzarem.
        ResponderPara(u, async () => { await Task.Delay(300); return Temporaria; });

        Task Disputar() => Task.WhenAll(new[] { a, b, a, b }.Select(i => Task.Run(() => EnviarAsync(i))));
        await Disputar();
        Assert.Single(Para(u));

        _relogio.Agora = _relogio.Agora.AddMinutes(15);
        ResponderPara(u, async () => { await Task.Delay(300); return new(StatusEnvioEmail.Enviado, "x"); });
        await Disputar();
        Assert.Equal(2, Para(u).Count);
        Assert.Equal(StatusEnvioEmail.Enviado, (await RegistroAsync(u))!.Status);
    }

    [Fact]
    public async Task Nao_envia_para_quem_desligou_esta_inativo_ou_nao_tem_avisos()
    {
        var desligou = await ComEstoqueBaixoAsync();
        await GravarAsync(desligou, new ConfiguracaoNotificacao { ReceberResumoEmail = false });
        var semEsseAviso = await ComEstoqueBaixoAsync();
        await GravarAsync(semEsseAviso, new ConfiguracaoNotificacao { NotificarEstoqueBaixo = false });
        var inativo = await ComEstoqueBaixoAsync(ativo: false);
        var semAvisos = await _api.NovoUsuarioAsync();
        var recebe = await ComEstoqueBaixoAsync();

        await using var api = Instancia();
        await EnviarAsync(api);

        Assert.Single(Para(recebe));
        foreach (var u in new[] { desligou, semEsseAviso, inativo, semAvisos })
        {
            Assert.Empty(Para(u));
            Assert.Null(await RegistroAsync(u));
        }
    }

    [Theory]
    [InlineData("Notificacoes:EmailHabilitado", "false")]
    [InlineData("Email:ChaveApiBrevo", "")]
    [InlineData("Email:Remetente", "")]
    [InlineData("Frontend:BaseUrl", "")]
    [InlineData("Frontend:BaseUrl", "http://site-sem-https.com")]
    [InlineData("Frontend:BaseUrl", "javascript:alert(1)")]
    public async Task Desligado_ou_mal_configurado_nao_envia_nem_derruba_a_API(string chave, string valor)
    {
        await ComEstoqueBaixoAsync();
        await using var api = Instancia((chave, valor));
        Assert.Equal(new ResultadoResumos(0, 0), await EnviarAsync(api));
        Assert.Empty(_emails.Resumos);
        Assert.Equal(HttpStatusCode.OK, (await api.CreateClient().GetAsync("/health")).StatusCode);
    }

    [Fact]
    public async Task Falha_temporaria_espera_cada_vez_mais_e_desiste_na_quarta()
    {
        var u = await ComEstoqueBaixoAsync();
        await using var api = Instancia();
        ResponderPara(u, () => Task.FromResult(Temporaria));

        await EnviarAsync(api);
        var tentativas = 1;
        foreach (var espera in new[] { 10, 20, 40 })
        {
            _relogio.Agora = _relogio.Agora.AddMinutes(espera - 1);
            await EnviarAsync(api);
            Assert.Equal(tentativas, Para(u).Count);
            _relogio.Agora = _relogio.Agora.AddMinutes(1);
            await EnviarAsync(api);
            Assert.Equal(++tentativas, Para(u).Count);
        }

        var registro = (await RegistroAsync(u))!;
        Assert.Equal(StatusEnvioEmail.Falhou, registro.Status);
        Assert.Equal(4, registro.Tentativas);
        Assert.Equal("O Brevo respondeu 503.", registro.Erro);
        _relogio.Agora = NaLoja(Hoje, 23);
        await EnviarAsync(api);
        Assert.Equal(4, Para(u).Count);
    }

    [Fact]
    public async Task Espera_pedida_pelo_provedor_vale_se_for_maior_e_o_ciclo_para()
    {
        var u = await ComEstoqueBaixoAsync();
        var seguinte = await ComEstoqueBaixoAsync();
        await using var api = Instancia();
        ResponderPara(u, () => Task.FromResult(Temporaria with { Aguardar = TimeSpan.FromHours(1) }));
        await EnviarAsync(api);
        Assert.Equal(_relogio.Agora.AddHours(1), (await RegistroAsync(u))!.ProximaTentativaEm);

        // Os demais não insistem no mesmo ciclo, mas recebem no próximo.
        Assert.Empty(Para(seguinte));
        await EnviarAsync(api);
        Assert.Single(Para(seguinte));
    }

    [Fact]
    public async Task Resultado_incerto_ou_API_interrompida_nao_repete()
    {
        var incerto = await ComEstoqueBaixoAsync();
        var interrompido = await ComEstoqueBaixoAsync();
        await GravarAsync(interrompido, new EnvioEmail
        {
            Tipo = TipoEmail.ResumoDiario, DataReferencia = Hoje, Status = StatusEnvioEmail.Enviando,
            Tentativas = 1, UltimaTentativaEm = _relogio.Agora
        });
        ResponderPara(incerto, () => Task.FromResult(new ResultadoEnvioEmail(StatusEnvioEmail.Incerto, Erro: "x")));
        await using var api = Instancia();

        await EnviarAsync(api);
        // Ainda pode haver outra instância enviando.
        Assert.Equal(StatusEnvioEmail.Enviando, (await RegistroAsync(interrompido))!.Status);
        _relogio.Agora = _relogio.Agora.AddHours(3);
        await EnviarAsync(api);

        Assert.Single(Para(incerto));
        Assert.Empty(Para(interrompido));
        Assert.Equal(StatusEnvioEmail.Incerto, (await RegistroAsync(incerto))!.Status);
        Assert.Equal(StatusEnvioEmail.Incerto, (await RegistroAsync(interrompido))!.Status);
    }

    [Fact]
    public async Task Endereco_invalido_e_erro_em_uma_conta_nao_atrapalham_as_outras()
    {
        var invalido = await ComEstoqueBaixoAsync(email: $"Fulano <f{Guid.NewGuid():N}@teste.local>");
        var comErro = await ComEstoqueBaixoAsync();
        var seguinte = await ComEstoqueBaixoAsync();
        ResponderPara(comErro, () => throw new TimeoutException("de propósito"));
        await using var api = Instancia();
        await EnviarAsync(api);

        Assert.Empty(Para(invalido));
        Assert.Equal(StatusEnvioEmail.Falhou, (await RegistroAsync(invalido))!.Status);
        Assert.Single(Para(seguinte));
    }

    [Fact]
    public async Task Conteudo_e_so_da_conta_escapado_separado_por_categoria_e_respeita_os_dias()
    {
        var u = await _api.NovoUsuarioAsync(nome: $"<b>Ana</b>{Guid.NewGuid():N}");
        await ComEstoqueBaixoAsync("Produto-de-outra-conta");
        var marca = new Marca { Nome = "Avon & Cia" };
        await GravarAsync(u, marca,
            new ConfiguracaoNotificacao { DiasAntecedenciaBoletos = 7 },
            new Produto { Nome = "<img src=x onerror=alert(1)>", QuantidadeEstoque = 0 },
            new Cliente { Nome = "Bia", Telefone = "71999990000", DataNascimento = new DateOnly(1990, 6, 15) });
        foreach (var dias in new[] { 7, 8, -1 })
            await GravarAsync(u, new PedidoCompra
            {
                MarcaId = marca.Id, Modalidade = ModalidadePagamentoCompra.PosPago,
                DataFaturamento = Hoje.AddDays(-21), DataVencimento = Hoje.AddDays(dias)
            });

        await using var api = Instancia();
        await EnviarAsync(api);

        var email = Assert.Single(Para(u));
        Assert.Equal("Resumo diário da Minha Perfumaria - 15/06/2027", email.Assunto);
        Assert.Contains("Contas vencidas (1)", email.Html);
        Assert.Contains("Produtos com estoque baixo (1)", email.Html);
        Assert.Contains("Aniversariantes do dia (1)", email.Html);
        Assert.DoesNotContain("Pagamentos pendentes", email.Html);
        Assert.Contains("vence em 22/06/2027", email.Html);
        Assert.DoesNotContain("23/06/2027", email.Html);
        Assert.DoesNotContain("Produto-de-outra-conta", email.Html + email.Texto);

        Assert.DoesNotContain("<img", email.Html);
        Assert.DoesNotContain("<b>", email.Html);
        Assert.Contains("&lt;img src=x", email.Html);
        Assert.Contains("Avon &amp; Cia", email.Html);
        Assert.Contains("href=\"https://loja.teste/painel/notificacoes\"", email.Html);
        Assert.Contains("https://loja.teste/painel/configuracoes/notificacoes", email.Texto);
        Assert.Contains("Avon & Cia", email.Texto);
    }

    [Fact]
    public void Categoria_longa_e_cortada_com_os_urgentes_primeiro()
    {
        var avisos = Enumerable.Range(1, 20).Select(i => new EventoNotificacao(
            i > 15 ? TipoNotificacao.ProdutoEsgotado : TipoNotificacao.EstoqueBaixo, PrioridadeNotificacao.Atencao,
            "t", $"Item-{i:D2}.", $"{i}", i, "Estoque")).ToList();
        var texto = ResumoDiarioTemplate.Montar(
            new Usuario { Nome = "Ana", Email = "a@b.c" }, Hoje, avisos, new FrontendConfiguracao { BaseUrl = "https://x.y" }).Texto;
        Assert.Contains("PRODUTOS COM ESTOQUE BAIXO (20)", texto);
        Assert.Contains("Item-16", texto);
        Assert.Contains("E mais 5 na Central", texto);
        Assert.DoesNotContain("Item-15", texto);
    }

    [Theory]
    [InlineData("Notificacoes:HorarioEnvio", "25:00")]
    [InlineData("Notificacoes:FusoHorario", "America/Cidade_Inexistente")]
    [InlineData("Notificacoes:FusoHorario", "")]
    [InlineData("Notificacoes:SegredoAgendador", "curto")]
    public void Configuracao_invalida_impede_a_inicializacao(string chave, string valor)
    {
        using var api = Instancia((chave, valor));
        Assert.ThrowsAny<Exception>(() => api.CreateClient());
    }

    // ---- Horário de Brasília ----

    [Theory]
    [InlineData("UTC")]
    [InlineData("Asia/Tokyo")]
    [InlineData("America/New_York")]
    public async Task Sai_as_08_05_de_Brasilia_seja_qual_for_o_fuso_do_servidor(string fusoDoServidor)
    {
        var u = await ComEstoqueBaixoAsync();
        _relogio.FusoDoServidor = TimeZoneInfo.FindSystemTimeZoneById(fusoDoServidor);
        await using var api = Instancia(("Notificacoes:HorarioEnvio", "08:05"));

        _relogio.Agora = new DateTime(2027, 6, 15, 11, 4, 59, DateTimeKind.Utc);
        await EnviarAsync(api);
        Assert.Empty(Para(u));

        _relogio.Agora = new DateTime(2027, 6, 15, 11, 5, 0, DateTimeKind.Utc);
        await EnviarAsync(api);
        Assert.Contains("15/06/2027", Assert.Single(Para(u)).Assunto);
        Assert.Equal(_relogio.Agora, (await RegistroAsync(u))!.EnviadoEm);
    }

    [Fact]
    public async Task Conta_sem_email_confirmado_nao_recebe()
    {
        var u = await ComEstoqueBaixoAsync();
        await _api.ConsultarAsync($"UPDATE \"Usuarios\" SET \"EmailVerificado\" = FALSE WHERE \"Id\" = {u.Id}");
        await using var api = Instancia();
        await EnviarAsync(api);

        // Mesmo que a conta perca a confirmação depois que a lista foi lida.
        await using var escopo = api.Services.CreateAsyncScope();
        escopo.ServiceProvider.GetRequiredService<UsuarioAtual>().AssumirSemRequisicao(u.Id);
        Assert.Null(await escopo.ServiceProvider.GetRequiredService<IResumoDiarioServico>().EnviarAsync());
        Assert.Empty(Para(u));
    }

    // ---- Agendador externo ----

    private const string Segredo = "segredo-do-agendador-somente-de-teste-1234";
    private static readonly (string, string) ComSegredo = ("Notificacoes:SegredoAgendador", Segredo);

    private static async Task<HttpResponseMessage> ChamarAsync(HttpClient cliente, string? segredo)
    {
        var pedido = new HttpRequestMessage(HttpMethod.Post, "/api/agendador/resumo-diario");
        if (segredo is not null)
            pedido.Headers.Add("X-Agendador-Segredo", segredo);
        return await cliente.SendAsync(pedido);
    }

    [Fact]
    public async Task Agendador_recupera_atraso_e_falha_no_mesmo_dia_sem_repetir()
    {
        var u = await ComEstoqueBaixoAsync();
        await using var api = Instancia(ComSegredo, ("Notificacoes:HorarioEnvio", "08:05"));
        var cliente = api.CreateClient();

        async Task<JsonElement> Chamar()
        {
            var resposta = await ChamarAsync(cliente, Segredo);
            Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
            return await resposta.Content.ReadFromJsonAsync<JsonElement>();
        }

        _relogio.Agora = NaLoja(Hoje, 8, 4);
        Assert.Equal("15/06/2027 08:04", (await Chamar()).GetProperty("horarioBrasilia").GetString());
        Assert.Empty(Para(u));

        // A API estava suspensa às 08:05 e só acordou às 10:40. O Brevo falha na primeira vez.
        ResponderPara(u, () => Task.FromResult(Temporaria));
        _relogio.Agora = NaLoja(Hoje, 10, 40);
        Assert.True((await Chamar()).GetProperty("naoEnviados").GetInt32() >= 1);
        Assert.Equal(StatusEnvioEmail.FalhaTemporaria, (await RegistroAsync(u))!.Status);

        ResponderPara(u, () => Task.FromResult(new ResultadoEnvioEmail(StatusEnvioEmail.Enviado, "x")));
        _relogio.Agora = NaLoja(Hoje, 11, 10);
        Assert.True((await Chamar()).GetProperty("enviados").GetInt32() >= 1);
        Assert.Equal(2, Para(u).Count);

        // 23:59 em Brasília já é o dia seguinte em UTC, mas o resumo do dia já saiu.
        _relogio.Agora = NaLoja(Hoje, 23, 59);
        await Chamar();
        Assert.Equal(2, Para(u).Count);
        Assert.Equal(StatusEnvioEmail.Enviado, (await RegistroAsync(u))!.Status);
    }

    [Fact]
    public async Task Agendador_exige_o_segredo()
    {
        var u = await ComEstoqueBaixoAsync();
        await using var api = Instancia(ComSegredo);
        foreach (var errado in new[] { null, "", "errado", Segredo + "x", Segredo.ToUpperInvariant() })
            Assert.Equal(HttpStatusCode.Unauthorized, (await ChamarAsync(api.CreateClient(), errado)).StatusCode);

        // O login de uma conta não substitui o segredo.
        var logada = api.CreateClient();
        logada.DefaultRequestHeaders.Authorization = _api.ClienteCom(u).DefaultRequestHeaders.Authorization;
        Assert.Equal(HttpStatusCode.Unauthorized, (await ChamarAsync(logada, null)).StatusCode);

        // Sem segredo configurado, o endpoint fica fechado, inclusive para um cabeçalho vazio.
        await using var semSegredo = Instancia();
        foreach (var tentativa in new[] { null, "", Segredo })
            Assert.Equal(HttpStatusCode.Unauthorized, (await ChamarAsync(semSegredo.CreateClient(), tentativa)).StatusCode);

        Assert.Empty(Para(u));
    }

    [Fact]
    public async Task Agendador_tem_limite_de_tentativas()
    {
        await using var api = Instancia(ComSegredo);
        var cliente = api.CreateClient();
        for (var i = 0; i < PoliticasDeLimite.TentativasDeAcessoPorMinuto; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await ChamarAsync(cliente, "errado")).StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await ChamarAsync(cliente, Segredo)).StatusCode);
    }

    // ---- Painel ----

    [Fact]
    public async Task Painel_mostra_so_os_envios_da_conta_com_horarios_em_UTC()
    {
        var (u, outra) = (await ComEstoqueBaixoAsync(), await _api.NovoUsuarioAsync());
        await using var api = Instancia(("Notificacoes:HorarioEnvio", "08:05"));
        _relogio.Agora = NaLoja(Hoje, 8, 5);
        await EnviarAsync(api);

        async Task<JsonElement> Painel(Usuario usuario)
        {
            var cliente = api.CreateClient();
            cliente.DefaultRequestHeaders.Authorization = _api.ClienteCom(usuario).DefaultRequestHeaders.Authorization;
            return await cliente.GetFromJsonAsync<JsonElement>("/api/configuracoes-notificacoes/resumos");
        }

        var painel = await Painel(u);
        Assert.True(painel.GetProperty("envioLigado").GetBoolean());
        Assert.Equal("08:05", painel.GetProperty("horarioEnvio").GetString());
        var envio = Assert.Single(painel.GetProperty("envios").EnumerateArray());
        Assert.Equal("2027-06-15", envio.GetProperty("dataReferencia").GetString());
        Assert.Equal((int)StatusEnvioEmail.Enviado, envio.GetProperty("status").GetInt32());
        Assert.Equal("2027-06-15T11:05:00Z", envio.GetProperty("enviadoEm").GetString());

        Assert.Empty((await Painel(outra)).GetProperty("envios").EnumerateArray());
    }
}

/// <summary>Conversa com o Brevo, com a resposta HTTP simulada e sem rede.</summary>
public class EnvioPeloBrevoTests
{
    private class Brevo(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        public string? Corpo;
        public HttpRequestMessage? Pedido;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage pedido, CancellationToken c)
        {
            (Pedido, Corpo) = (pedido, await pedido.Content!.ReadAsStringAsync(c));
            return responder(pedido);
        }
    }

    private class Registro : ILogger<EmailSmtpServico>
    {
        public string Texto = "";
        public IDisposable? BeginScope<T>(T state) where T : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<T>(LogLevel nivel, EventId id, T estado, Exception? erro, Func<T, Exception?, string> formatar) =>
            Texto += $"{formatar(estado, erro)} {erro}";
    }

    private static readonly MensagemEmail Mensagem = new("ana@teste.local", "Assunto", "<p>Olá</p>", "Olá");
    private readonly Registro _log = new();

    private EmailSmtpServico Servico(Brevo brevo) => new(
        new HttpClient(brevo),
        new EmailConfiguracao { ChaveApiBrevo = "chave-secreta", Remetente = "loja@teste.local" },
        _log);

    private static HttpResponseMessage Resposta(int status, string corpo) =>
        new((HttpStatusCode)status) { Content = new StringContent(corpo, System.Text.Encoding.UTF8, "application/json") };

    [Fact]
    public async Task Envia_html_e_texto_com_a_chave_so_no_cabecalho_e_guarda_o_identificador()
    {
        var brevo = new Brevo(_ => Resposta(201, """{"messageId":"<1@relay>"}"""));
        Assert.Equal(new ResultadoEnvioEmail(StatusEnvioEmail.Enviado, "<1@relay>"), await Servico(brevo).EnviarHtmlAsync(Mensagem));

        Assert.Equal("https://api.brevo.com/v3/smtp/email", brevo.Pedido!.RequestUri!.ToString());
        Assert.Equal("chave-secreta", brevo.Pedido.Headers.GetValues("api-key").Single());
        Assert.DoesNotContain("chave-secreta", brevo.Corpo);
        var corpo = JsonDocument.Parse(brevo.Corpo!).RootElement;
        Assert.Equal("<p>Olá</p>", corpo.GetProperty("htmlContent").GetString());
        Assert.Equal("Olá", corpo.GetProperty("textContent").GetString());
        Assert.Equal("ana@teste.local", corpo.GetProperty("to")[0].GetProperty("email").GetString());
        Assert.Equal("Minha Perfumaria", corpo.GetProperty("sender").GetProperty("name").GetString());
    }

    [Theory]
    [InlineData(400, "invalid_parameter", StatusEnvioEmail.Falhou)]
    [InlineData(400, "not_enough_credits", StatusEnvioEmail.FalhaTemporaria)]
    [InlineData(401, "unauthorized", StatusEnvioEmail.FalhaTemporaria)]
    [InlineData(402, "x", StatusEnvioEmail.FalhaTemporaria)]
    [InlineData(403, "x", StatusEnvioEmail.FalhaTemporaria)]
    [InlineData(429, "x", StatusEnvioEmail.FalhaTemporaria)]
    [InlineData(503, "x", StatusEnvioEmail.FalhaTemporaria)]
    [InlineData(500, "x", StatusEnvioEmail.Incerto)]
    [InlineData(504, "x", StatusEnvioEmail.Incerto)]
    public async Task Cada_recusa_tem_o_tratamento_certo_sem_guardar_a_mensagem(int http, string codigo, StatusEnvioEmail esperado)
    {
        var resultado = await Servico(new Brevo(_ =>
        {
            var r = Resposta(http, $$"""{"code":"{{codigo}}","message":"ana@teste.local do IP 1.2.3.4"}""");
            r.Headers.Add("x-sib-ratelimit-reset", "45");
            return r;
        })).EnviarHtmlAsync(Mensagem);

        Assert.Equal(esperado, resultado.Status);
        Assert.Equal($"O Brevo respondeu {http} ({codigo}).", resultado.Erro);
        Assert.Equal(http == 429 ? TimeSpan.FromSeconds(45) : null, resultado.Aguardar);
    }

    [Fact]
    public async Task Sem_conexao_pode_repetir_mas_sem_resposta_e_incerto_e_corpo_estranho_nao_quebra()
    {
        async Task<StatusEnvioEmail> Com(Func<HttpRequestMessage, HttpResponseMessage> r) =>
            (await Servico(new Brevo(r)).EnviarHtmlAsync(Mensagem)).Status;

        Assert.Equal(StatusEnvioEmail.FalhaTemporaria, await Com(_ => throw new HttpRequestException(HttpRequestError.ConnectionError)));
        Assert.Equal(StatusEnvioEmail.Incerto, await Com(_ => throw new HttpRequestException(HttpRequestError.ResponseEnded)));
        Assert.Equal(StatusEnvioEmail.Incerto, await Com(_ => throw new TaskCanceledException()));
        Assert.Equal(StatusEnvioEmail.Enviado, await Com(_ => Resposta(201, "não é json")));
        Assert.Equal(StatusEnvioEmail.Incerto, await Com(_ => Resposta(502, "<html>")));
        Assert.Equal(StatusEnvioEmail.Falhou, await Com(_ => Resposta(400, "[]")));
    }

    [Fact]
    public async Task Recuperacao_de_senha_continua_enviando_texto_simples_e_sem_lancar_erro()
    {
        var brevo = new Brevo(_ => Resposta(201, "{}"));
        Assert.True(await Servico(brevo).EnviarAsync("ana@teste.local", "Código", "123456"));
        var corpo = JsonDocument.Parse(brevo.Corpo!).RootElement;
        Assert.Equal("123456", corpo.GetProperty("textContent").GetString());
        Assert.False(corpo.TryGetProperty("htmlContent", out _));

        Assert.False(await Servico(new Brevo(_ => Resposta(401,
            """{"code":"unauthorized","message":"ana@teste.local do IP 1.2.3.4"}"""))).EnviarAsync("ana@teste.local", "Código", "123456"));
        Assert.Contains("O Brevo respondeu 401 (unauthorized).", _log.Texto);
        Assert.DoesNotContain("1.2.3.4", _log.Texto);
        Assert.DoesNotContain("ana@teste.local", _log.Texto);
        Assert.Contains("401", _log.Texto);
        Assert.DoesNotContain("chave-secreta", _log.Texto);
        Assert.DoesNotContain("123456", _log.Texto);
    }
}
