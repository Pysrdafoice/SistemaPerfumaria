using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Regras;
using SistemaPerfumaria.API.Servicos;

namespace SistemaPerfumaria.Tests;

public class VerificacaoEmailTests : IClassFixture<AmbienteDeTeste>
{
    private readonly AmbienteDeTeste _api;

    public VerificacaoEmailTests(AmbienteDeTeste api) => _api = api;

    private static string NovoEmail() => $"{Guid.NewGuid():N}@teste.local";

    /// <summary>Cada chamada sai de um "IP" diferente, para o limite por IP não misturar os testes.</summary>
    private static async Task<(HttpStatusCode Status, JsonElement Corpo)> PostarAsync(
        HttpClient cliente, string rota, object corpo)
    {
        var pedido = new HttpRequestMessage(HttpMethod.Post, $"/api/Auth/{rota}") { Content = JsonContent.Create(corpo) };
        pedido.Headers.Add("CF-Connecting-IP", Guid.NewGuid().ToString());
        var resposta = await cliente.SendAsync(pedido);
        return (resposta.StatusCode, await resposta.Content.ReadFromJsonAsync<JsonElement>());
    }

    private Task<(HttpStatusCode Status, JsonElement Corpo)> PostarAsync(string rota, object corpo) =>
        PostarAsync(_api.CreateClient(), rota, corpo);

    private static object Cadastro(string email) => new
    {
        nome = email.Split('@')[0], email, senha = AmbienteDeTeste.Senha,
        aceitouPolitica = true, versaoPolitica = PoliticaPrivacidade.VersaoAtual
    };

    private Task<(HttpStatusCode Status, JsonElement Corpo)> EntrarAsync(string email, string senha = AmbienteDeTeste.Senha) =>
        PostarAsync("login", new { email, senha });

    private Task<(HttpStatusCode Status, JsonElement Corpo)> ConfirmarAsync(string token) =>
        PostarAsync("confirmar-email", new { token });

    private List<MensagemEmail> EmailsPara(string email) => _api.Emails.Resumos.Where(m => m.Para == email).ToList();

    private static string TokenDe(MensagemEmail mensagem) =>
        Regex.Match(mensagem.Texto, @"/confirmar-email#token=([A-Za-z0-9_-]+)").Groups[1].Value;

    private async Task<string> CadastrarAsync(string email)
    {
        var (status, _) = await PostarAsync("cadastrar", Cadastro(email));
        Assert.Equal(HttpStatusCode.OK, status);
        return TokenDe(Assert.Single(EmailsPara(email)));
    }

    /// <summary>Altera os pedidos de confirmação de uma conta, para simular a passagem do tempo.</summary>
    private Task AlterarPedidosAsync(string email, string alteracao) => _api.ConsultarAsync(
        $"""UPDATE verificacoes_email SET {alteracao} WHERE "UsuarioId" = (SELECT "Id" FROM "Usuarios" WHERE "Email" = '{email}')""");

    private Task PassarDoIntervaloAsync(string email) =>
        AlterarPedidosAsync(email, "\"CriadoEm\" = \"CriadoEm\" - interval '61 seconds'");

    private static void ConferirErro(
        (HttpStatusCode Status, JsonElement Corpo) resposta, HttpStatusCode status, string codigo)
    {
        Assert.Equal(status, resposta.Status);
        Assert.Equal(codigo, resposta.Corpo.GetProperty("codigo").GetString());
        Assert.False(string.IsNullOrWhiteSpace(resposta.Corpo.GetProperty("detail").GetString()));
    }

    [Fact]
    public async Task Cadastro_envia_a_confirmacao_e_nao_inicia_sessao()
    {
        var email = NovoEmail();
        var (status, corpo) = await PostarAsync("cadastrar", Cadastro(email));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.True(corpo.GetProperty("emailEnviado").GetBoolean());
        Assert.False(corpo.TryGetProperty("token", out _));

        var mensagem = Assert.Single(EmailsPara(email));
        var token = TokenDe(mensagem);
        Assert.True(token.Length >= 43, "O token precisa de 256 bits.");
        Assert.Contains($"https://perfumaria.teste/confirmar-email#token={token}", mensagem.Html);
        Assert.DoesNotContain(token, corpo.ToString());
    }

    [Fact]
    public async Task Banco_guarda_so_o_hash_do_token_com_validade_de_30_minutos()
    {
        var email = NovoEmail();
        var token = await CadastrarAsync(email);

        var linha = Assert.Single(await _api.ConsultarAsync($"""
            SELECT v::text, v."TokenHash", extract(epoch FROM v."ExpiraEmUtc" - v."CriadoEm")::int
            FROM verificacoes_email v JOIN "Usuarios" u ON u."Id" = v."UsuarioId" WHERE u."Email" = '{email}'
            """));
        Assert.DoesNotContain(token, linha[0]);
        Assert.Matches("^[0-9A-F]{64}$", linha[1]);
        Assert.Equal("1800", linha[2]);
    }

    [Fact]
    public async Task Login_so_funciona_depois_de_confirmar()
    {
        var email = NovoEmail();
        var token = await CadastrarAsync(email);

        var antes = await EntrarAsync(email);
        ConferirErro(antes, HttpStatusCode.Forbidden, "email_nao_verificado");
        Assert.False(antes.Corpo.TryGetProperty("token", out _));

        var confirmacao = await ConfirmarAsync(token);
        Assert.Equal(HttpStatusCode.OK, confirmacao.Status);
        // Confirmar não é entrar: a resposta não traz sessão.
        Assert.False(confirmacao.Corpo.TryGetProperty("token", out _));

        var depois = await EntrarAsync(email);
        Assert.Equal(HttpStatusCode.OK, depois.Status);
        var c = _api.ClienteCom(depois.Corpo.GetProperty("token").GetString()!);
        Assert.Equal("[]", await c.GetStringAsync("/api/Clientes"));
    }

    [Fact]
    public async Task Senha_errada_nao_revela_que_a_conta_aguarda_confirmacao()
    {
        var email = NovoEmail();
        await CadastrarAsync(email);

        var pendente = await EntrarAsync(email, "senha-errada-123");
        var inexistente = await EntrarAsync(NovoEmail(), "senha-errada-123");
        Assert.Equal(HttpStatusCode.Unauthorized, pendente.Status);
        Assert.Equal(inexistente.Corpo.ToString(), pendente.Corpo.ToString());
    }

    [Fact]
    public async Task Token_expirado_e_recusado()
    {
        var email = NovoEmail();
        var token = await CadastrarAsync(email);
        await AlterarPedidosAsync(email, "\"ExpiraEmUtc\" = now() - interval '1 second'");

        ConferirErro(await ConfirmarAsync(token), HttpStatusCode.BadRequest, "token_expirado");
        Assert.Equal(HttpStatusCode.Forbidden, (await EntrarAsync(email)).Status);
    }

    [Theory]
    [InlineData("nao-existe")]
    [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA")]
    public async Task Token_invalido_e_recusado(string token) =>
        ConferirErro(await ConfirmarAsync(token), HttpStatusCode.BadRequest, "token_invalido");

    [Fact]
    public async Task Token_so_pode_ser_usado_uma_vez()
    {
        var email = NovoEmail();
        var token = await CadastrarAsync(email);

        Assert.Equal(HttpStatusCode.OK, (await ConfirmarAsync(token)).Status);
        ConferirErro(await ConfirmarAsync(token), HttpStatusCode.BadRequest, "token_utilizado");
        // Continua "já utilizado" mesmo depois do prazo.
        await AlterarPedidosAsync(email, "\"ExpiraEmUtc\" = now() - interval '1 day'");
        ConferirErro(await ConfirmarAsync(token), HttpStatusCode.BadRequest, "token_utilizado");
    }

    [Fact]
    public async Task Confirmacoes_simultaneas_aceitam_so_uma()
    {
        var token = await CadastrarAsync(NovoEmail());
        var respostas = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => ConfirmarAsync(token)));

        Assert.Single(respostas, r => r.Status == HttpStatusCode.OK);
        Assert.All(respostas.Where(r => r.Status != HttpStatusCode.OK),
            r => ConferirErro(r, HttpStatusCode.BadRequest, "token_utilizado"));
    }

    [Fact]
    public async Task Token_de_uma_conta_nao_confirma_outra_nem_serve_como_login()
    {
        var (deA, deB) = (NovoEmail(), NovoEmail());
        var token = await CadastrarAsync(deA);
        await CadastrarAsync(deB);

        // Ninguém entra na API com o token de confirmação.
        Assert.Equal(HttpStatusCode.Unauthorized, (await _api.ClienteCom(token).GetAsync("/api/Clientes")).StatusCode);

        // Quem está logada em outra conta confirma só a dona do token.
        Assert.Equal(HttpStatusCode.OK, (await PostarAsync(_api.B, "confirmar-email", new { token })).Status);
        Assert.Equal(HttpStatusCode.OK, (await EntrarAsync(deA)).Status);
        Assert.Equal(HttpStatusCode.Forbidden, (await EntrarAsync(deB)).Status);
    }

    [Fact]
    public async Task Reenvio_invalida_o_link_anterior()
    {
        var email = NovoEmail();
        var antigo = await CadastrarAsync(email);
        await PassarDoIntervaloAsync(email);

        Assert.Equal(HttpStatusCode.OK, (await PostarAsync("reenviar-confirmacao", new { email })).Status);
        var novo = TokenDe(EmailsPara(email)[1]);

        Assert.NotEqual(antigo, novo);
        ConferirErro(await ConfirmarAsync(antigo), HttpStatusCode.BadRequest, "token_invalido");
        Assert.Equal(HttpStatusCode.OK, (await ConfirmarAsync(novo)).Status);
    }

    [Fact]
    public async Task Reenvio_respeita_o_intervalo_de_um_minuto()
    {
        var email = NovoEmail();
        var token = await CadastrarAsync(email);

        Assert.Equal(HttpStatusCode.OK, (await PostarAsync("reenviar-confirmacao", new { email })).Status);
        Assert.Single(EmailsPara(email));
        // O pedido recusado não derruba o link que já foi enviado.
        Assert.Equal(HttpStatusCode.OK, (await ConfirmarAsync(token)).Status);
    }

    [Fact]
    public async Task Reenvio_para_em_cinco_emails_por_hora()
    {
        var email = NovoEmail();
        await CadastrarAsync(email);
        for (var i = 0; i < 6; i++)
        {
            await PassarDoIntervaloAsync(email);
            await PostarAsync("reenviar-confirmacao", new { email });
        }
        Assert.Equal(5, EmailsPara(email).Count);

        await AlterarPedidosAsync(email, "\"CriadoEm\" = \"CriadoEm\" - interval '1 hour'");
        await PostarAsync("reenviar-confirmacao", new { email });
        Assert.Equal(6, EmailsPara(email).Count);
    }

    [Fact]
    public async Task Reenvios_simultaneos_mandam_um_email_so()
    {
        var email = NovoEmail();
        await CadastrarAsync(email);
        await PassarDoIntervaloAsync(email);

        var respostas = await Task.WhenAll(
            Enumerable.Range(0, 6).Select(_ => PostarAsync("reenviar-confirmacao", new { email })));
        Assert.All(respostas, r => Assert.Equal(HttpStatusCode.OK, r.Status));
        Assert.Equal(2, EmailsPara(email).Count);
        Assert.Equal(HttpStatusCode.OK, (await ConfirmarAsync(TokenDe(EmailsPara(email)[1]))).Status);
    }

    [Fact]
    public async Task Reenvio_responde_igual_para_qualquer_email()
    {
        var pendente = NovoEmail();
        await CadastrarAsync(pendente);
        await PassarDoIntervaloAsync(pendente);
        var inativo = await _api.NovoUsuarioAsync(ativo: false);
        var inexistente = NovoEmail();

        var respostas = new List<string>();
        foreach (var email in new[] { pendente, _api.UsuarioA.Email, inativo.Email, inexistente })
        {
            var (status, corpo) = await PostarAsync("reenviar-confirmacao", new { email });
            Assert.Equal(HttpStatusCode.OK, status);
            respostas.Add(corpo.ToString());
        }
        Assert.Single(respostas.Distinct());
        Assert.Equal(2, EmailsPara(pendente).Count);
        Assert.Empty(EmailsPara(_api.UsuarioA.Email));
        Assert.Empty(EmailsPara(inativo.Email));
        Assert.Empty(EmailsPara(inexistente));
    }

    [Theory]
    [InlineData("confirmar-email")]
    [InlineData("reenviar-confirmacao")]
    public async Task Rotas_de_confirmacao_tem_limite_por_IP(string rota)
    {
        var ip = Guid.NewGuid().ToString();
        var cliente = _api.CreateClient();
        cliente.DefaultRequestHeaders.Add("CF-Connecting-IP", ip);
        // Corpo vazio: conta no limite sem esperar o tempo mínimo do reenvio.
        for (var i = 0; i < PoliticasDeLimite.TentativasDeAcessoPorMinuto; i++)
            Assert.Equal(HttpStatusCode.BadRequest, (await cliente.PostAsJsonAsync($"/api/Auth/{rota}", new { })).StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await cliente.PostAsJsonAsync($"/api/Auth/{rota}", new { })).StatusCode);
    }

    [Fact]
    public async Task Conta_sem_confirmacao_nao_recebe_notificacoes_nem_resumo()
    {
        var email = NovoEmail();
        var token = await CadastrarAsync(email);
        var id = int.Parse((await _api.ConsultarAsync($"SELECT \"Id\" FROM \"Usuarios\" WHERE \"Email\" = '{email}'"))[0][0]);

        async Task<IReadOnlyList<int>> Atendidas()
        {
            using var escopo = _api.Services.CreateScope();
            return await escopo.ServiceProvider.GetRequiredService<IUsuarioRepositorio>().ListarIdsAtivosAsync();
        }

        Assert.DoesNotContain(id, await Atendidas());
        await ConfirmarAsync(token);
        Assert.Contains(id, await Atendidas());
    }

    private class Brevo(Func<HttpResponseMessage> responder) : HttpMessageHandler
    {
        public string Corpo = "";
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage pedido, CancellationToken c)
        {
            Corpo = await pedido.Content!.ReadAsStringAsync(c);
            return responder();
        }
    }

    [Theory]
    [InlineData("recusa")]
    [InlineData("sem conexao")]
    [InlineData("erro inesperado")]
    public async Task Falha_no_Brevo_mantem_a_conta_e_permite_reenviar_sem_expor_nada(string falha)
    {
        var brevo = new Brevo(() => falha switch
        {
            "recusa" => new HttpResponseMessage(HttpStatusCode.Unauthorized)
                { Content = JsonContent.Create(new { code = "unauthorized", message = "IP 1.2.3.4 nao liberado" }) },
            "sem conexao" => throw new HttpRequestException(HttpRequestError.ConnectionError),
            _ => throw new InvalidOperationException("detalhe interno")
        });
        var log = new RegistroDeLog();
        // O serviço real do Brevo, com a rede simulada.
        using var api = _api.WithWebHostBuilder(b =>
        {
            b.ConfigureLogging(l => l.AddProvider(log).SetMinimumLevel(LogLevel.Trace));
            b.ConfigureTestServices(s => s.Replace(ServiceDescriptor.Singleton<IEmailServico>(p => new EmailSmtpServico(
                new HttpClient(brevo), new EmailConfiguracao { ChaveApiBrevo = "chave-secreta", Remetente = "loja@teste.local" },
                p.GetRequiredService<ILogger<EmailSmtpServico>>()))));
        });
        var email = NovoEmail();

        var (status, corpo) = await PostarAsync(api.CreateClient(), "cadastrar", Cadastro(email));
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.False(corpo.GetProperty("emailEnviado").GetBoolean());
        Assert.DoesNotContain("1.2.3.4", corpo.ToString());
        Assert.DoesNotContain("detalhe interno", corpo.ToString());

        var token = Regex.Match(brevo.Corpo, @"#token=([A-Za-z0-9_-]{43})").Groups[1].Value;
        Assert.NotEmpty(token);
        Assert.Contains("confirmação de e-mail", log.Texto);
        foreach (var segredo in new[] { token, "chave-secreta", AmbienteDeTeste.Senha, email, "1.2.3.4" })
            Assert.DoesNotContain(segredo, log.Texto);

        // Depois que o Brevo volta, o reenvio conclui o cadastro.
        Assert.Equal(HttpStatusCode.Forbidden, (await EntrarAsync(email)).Status);
        await PassarDoIntervaloAsync(email);
        await PostarAsync("reenviar-confirmacao", new { email });
        Assert.Equal(HttpStatusCode.OK, (await ConfirmarAsync(TokenDe(Assert.Single(EmailsPara(email))))).Status);
        Assert.Equal(HttpStatusCode.OK, (await EntrarAsync(email)).Status);
    }

    [Theory]
    [InlineData("")]
    [InlineData("http://site-sem-https.com")]
    public async Task Sem_endereco_https_do_site_nenhum_link_e_enviado(string baseUrl)
    {
        using var api = _api.WithWebHostBuilder(b => b.UseSetting("Frontend:BaseUrl", baseUrl));
        var email = NovoEmail();
        var (status, corpo) = await PostarAsync(api.CreateClient(), "cadastrar", Cadastro(email));
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.False(corpo.GetProperty("emailEnviado").GetBoolean());
        Assert.Empty(EmailsPara(email));
    }

    [Fact]
    public async Task Recuperar_a_senha_continua_funcionando_e_nao_confirma_o_email()
    {
        var email = NovoEmail();
        await CadastrarAsync(email);

        Assert.Equal(HttpStatusCode.OK, (await PostarAsync("esqueci-senha", new { email })).Status);
        var codigo = Regex.Match(_api.Emails.Enviados.Single(e => e.Para == email).Corpo, @"\b\d{6}\b").Value;
        const string novaSenha = "outra-senha-segura-1";
        Assert.Equal(HttpStatusCode.OK, (await PostarAsync("redefinir-senha", new { email, codigo, novaSenha })).Status);

        ConferirErro(await EntrarAsync(email, novaSenha), HttpStatusCode.Forbidden, "email_nao_verificado");
    }

    [Fact]
    public async Task Conta_criada_pelo_administrador_entra_sem_confirmar()
    {
        var email = NovoEmail();
        using var api = _api.WithWebHostBuilder(b =>
        {
            b.UseSetting("UsuariosIniciais:0:Nome", email.Split('@')[0]);
            b.UseSetting("UsuariosIniciais:0:Email", email);
            b.UseSetting("UsuariosIniciais:0:Senha", AmbienteDeTeste.Senha);
        });
        var (status, _) = await PostarAsync(api.CreateClient(), "login", new { email, senha = AmbienteDeTeste.Senha });
        Assert.Equal(HttpStatusCode.OK, status);
    }

    [Fact]
    public async Task Migration_libera_as_contas_antigas_e_bloqueia_so_as_novas()
    {
        var conexao = await AmbienteDeTeste.NovoBancoAsync();
        await using var contexto = AmbienteDeTeste.CriarContexto(conexao, null);
        var migrador = contexto.GetService<IMigrator>();

        // INSERT da versão anterior da API, que não conhece a coluna nova.
        Task<int> ContaDaVersaoAnterior(string nome) => contexto.Database.ExecuteSqlRawAsync(
            "INSERT INTO \"Usuarios\" (\"Nome\", \"Email\", \"SenhaHash\", \"Ativo\", \"CriadoEm\") VALUES ({0}, {1}, 'x', true, now())",
            nome, $"{nome}@teste.local");

        await migrador.MigrateAsync("20270101190757_AdicionaResumoDiarioEmail");
        await ContaDaVersaoAnterior("antiga");
        await migrador.MigrateAsync();
        await ContaDaVersaoAnterior("durante-o-deploy");

        var contas = await AmbienteDeTeste.ConsultarAsync(conexao,
            "SELECT \"Nome\", \"EmailVerificado\", \"EmailVerificadoEm\" IS NULL FROM \"Usuarios\" ORDER BY \"Id\"");
        Assert.Equal(new[] { "antiga", "True", "True" }, contas[0]);
        Assert.Equal(new[] { "durante-o-deploy", "False", "True" }, contas[1]);
    }
}
