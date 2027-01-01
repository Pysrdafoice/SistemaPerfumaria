using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.Middlewares;

namespace SistemaPerfumaria.Tests;

public class ProtecoesDaApiTests : IClassFixture<AmbienteDeTeste>
{
    private readonly AmbienteDeTeste _api;

    public ProtecoesDaApiTests(AmbienteDeTeste api) => _api = api;

    private HttpClient Visitante(string ip)
    {
        var cliente = _api.CreateClient();
        cliente.DefaultRequestHeaders.Add("CF-Connecting-IP", ip);
        return cliente;
    }

    private static Task<HttpResponseMessage> ErrarSenha(HttpClient cliente) =>
        cliente.PostAsJsonAsync("/api/Auth/login", new { email = "a@teste.local", senha = "errada" });

    [Fact]
    public async Task Login_bloqueia_apos_o_limite_mesmo_trocando_o_X_Forwarded_For()
    {
        var atacante = Visitante("203.0.113.1");
        for (var i = 0; i < PoliticasDeLimite.TentativasDeAcessoPorMinuto; i++)
        {
            atacante.DefaultRequestHeaders.Remove("X-Forwarded-For");
            atacante.DefaultRequestHeaders.Add("X-Forwarded-For", $"198.51.100.{i}");
            Assert.Equal(HttpStatusCode.Unauthorized, (await ErrarSenha(atacante)).StatusCode);
        }

        var bloqueada = await ErrarSenha(atacante);
        Assert.Equal(HttpStatusCode.TooManyRequests, bloqueada.StatusCode);
        Assert.Contains("Aguarde um minuto", await bloqueada.Content.ReadAsStringAsync());

        // Outra pessoa continua entrando.
        Assert.Equal(HttpStatusCode.Unauthorized, (await ErrarSenha(Visitante("203.0.113.2"))).StatusCode);
    }

    [Fact]
    public async Task Rotas_comuns_tambem_tem_limite_sem_afetar_o_health()
    {
        var insistente = Visitante("203.0.113.3");
        for (var i = 0; i < PoliticasDeLimite.RequisicoesSemLoginPorMinuto; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await insistente.GetAsync("/api/Clientes")).StatusCode);

        Assert.Equal(HttpStatusCode.TooManyRequests, (await insistente.GetAsync("/api/Clientes")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await insistente.GetAsync("/health")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _api.A.GetAsync("/api/Clientes")).StatusCode);
    }

    [Fact]
    public async Task Tipo_de_dado_errado_nao_mostra_nomes_internos()
    {
        foreach (var (rota, corpo) in new (string, object)[]
                 {
                     ("Vendas", new { itens = "x" }), ("Produtos", new { nome = "P", precoVenda = "abc" }),
                     ("Despesas", new { dataDespesa = "ontem" })
                 })
        {
            var resposta = await _api.A.PostAsJsonAsync($"/api/{rota}", corpo);
            var texto = await resposta.Content.ReadAsStringAsync();
            Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
            Assert.DoesNotContain("System.", texto);
            Assert.DoesNotContain("SistemaPerfumaria", texto);
        }
    }

    [Fact]
    public async Task Erro_vindo_de_biblioteca_vira_500_sem_a_mensagem_original()
    {
        var contexto = new DefaultHttpContext { Response = { Body = new MemoryStream() } };
        var middleware = new TratamentoDeExcecoesMiddleware(
            requisicao => Task.FromException(Assert.ThrowsAny<InvalidOperationException>(() => Array.Empty<int>().First())),
            NullLogger<TratamentoDeExcecoesMiddleware>.Instance);

        await middleware.InvokeAsync(contexto);

        contexto.Response.Body.Position = 0;
        var texto = await new StreamReader(contexto.Response.Body).ReadToEndAsync();
        Assert.Equal(StatusCodes.Status500InternalServerError, contexto.Response.StatusCode);
        Assert.DoesNotContain("Sequence", texto);
    }

    private class ContadorDeErros : ILogger<TratamentoDeExcecoesMiddleware>
    {
        public int Erros;
        public IDisposable? BeginScope<T>(T state) where T : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<T>(LogLevel nivel, EventId id, T estado, Exception? erro, Func<T, Exception?, string> formatar) =>
            Erros += nivel >= LogLevel.Error ? 1 : 0;
    }

    [Theory]
    [InlineData(true, 0)]
    [InlineData(false, 1)]
    public async Task Consulta_abandonada_pelo_navegador_nao_e_registrada_como_erro(bool abandonada, int erros)
    {
        var contexto = new DefaultHttpContext
        {
            Response = { Body = new MemoryStream() }, RequestAborted = new CancellationToken(abandonada)
        };
        var log = new ContadorDeErros();
        var middleware = new TratamentoDeExcecoesMiddleware(
            _ => Task.FromException(new TaskCanceledException()), log);

        await middleware.InvokeAsync(contexto);

        Assert.Equal(erros, log.Erros);
    }

    [Fact]
    public async Task Queda_do_banco_aparece_so_no_health_do_banco_e_sem_detalhes()
    {
        var banco = await _api.CreateClient().GetAsync("/health/banco");
        Assert.Equal(HttpStatusCode.OK, banco.StatusCode);
        Assert.Equal("Healthy", await banco.Content.ReadAsStringAsync());

        using var semBanco = _api.WithWebHostBuilder(b => b.UseSetting(
            "ConnectionStrings:ConexaoPadrao", "Host=localhost;Port=1;Database=x;Username=usuario-x;Password=senha-x;Timeout=2"));
        var cliente = semBanco.CreateClient();

        var fora = await cliente.GetAsync("/health/banco");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, fora.StatusCode);
        Assert.Equal("Unhealthy", await fora.Content.ReadAsStringAsync());
        // Continua de pé: o Render não deve reiniciar a API por causa do banco.
        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/health")).StatusCode);
    }

    [Fact]
    public async Task Respostas_trazem_os_cabecalhos_de_seguranca()
    {
        var resposta = await _api.CreateClient().GetAsync("/api/Clientes");
        Assert.Equal("nosniff", Assert.Single(resposta.Headers.GetValues("X-Content-Type-Options")));
        Assert.Equal("DENY", Assert.Single(resposta.Headers.GetValues("X-Frame-Options")));
    }
}
