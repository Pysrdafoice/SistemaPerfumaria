using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using SistemaPerfumaria.API.Regras;

namespace SistemaPerfumaria.Tests;

public class RotasSemLoginTests : IClassFixture<AmbienteDeTeste>
{
    private readonly AmbienteDeTeste _api;

    public RotasSemLoginTests(AmbienteDeTeste api) => _api = api;

    [Fact]
    public async Task So_agendador_cadastro_confirmacao_login_recuperacao_e_health_dispensam_login()
    {
        var anonimo = _api.CreateClient();
        var rotas = _api.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>().ToList();

        var abertas = rotas.Where(r => r.Metadata.GetMetadata<IAllowAnonymous>() is not null)
            .Select(r => r.RoutePattern.RawText!.TrimStart('/').ToLowerInvariant()).Order();
        Assert.Equal(new[] { "api/agendador/execucoes", "api/agendador/resumo-diario", "api/auth/cadastrar", "api/auth/confirmar-email", "api/auth/esqueci-senha", "api/auth/login", "api/auth/redefinir-senha", "api/auth/reenviar-confirmacao", "api/homologacao/emails", "api/homologacao/resumo-diario", "api/webhooks/brevo", "health", "health/banco" }, abertas);

        foreach (var rota in rotas.Where(r => r.Metadata.GetMetadata<IAllowAnonymous>() is null))
        {
            var caminho = "/" + Regex.Replace(rota.RoutePattern.RawText!, @"\{(\w+)[^}]*\}", m => m.Groups[1].Value == "tipo" ? "produto" : "1");
            foreach (var metodo in rota.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods)
            {
                var resposta = await anonimo.SendAsync(new HttpRequestMessage(new HttpMethod(metodo), caminho));
                Assert.True(resposta.StatusCode == HttpStatusCode.Unauthorized, $"{metodo} {caminho}: {(int)resposta.StatusCode}");
            }
        }
    }

    [Fact]
    public async Task Conta_nova_comeca_vazia_mesmo_enviando_o_token_de_outra_pessoa()
    {
        // O cliente de A envia o token de A junto com o cadastro.
        var resposta = await _api.A.PostAsJsonAsync("/api/Auth/cadastrar", new
        {
            nome = "Dona C", email = "c@teste.local", senha = AmbienteDeTeste.Senha,
            aceitouPolitica = true, versaoPolitica = PoliticaPrivacidade.VersaoAtual
        });
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var link = Assert.Single(_api.Emails.Resumos, m => m.Para == "c@teste.local").Texto;
        var confirmacao = Regex.Match(link, @"#token=([\w-]+)").Groups[1].Value;
        Assert.Equal(HttpStatusCode.OK, (await _api.A.PostAsJsonAsync("/api/Auth/confirmar-email", new { token = confirmacao })).StatusCode);
        var login = await _api.A.PostAsJsonAsync("/api/Auth/login", new { email = "c@teste.local", senha = AmbienteDeTeste.Senha });
        var token = (await login.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("token").GetString()!;

        var c = _api.ClienteCom(token);
        foreach (var rota in new[] { "Marcas", "Categorias", "Produtos", "Clientes", "Vendas", "Parcelas", "Despesas", "Notas", "PedidosCompra", "Auditoria", "Estoque/movimentacoes" })
            Assert.Equal("[]", await c.GetStringAsync($"/api/{rota}"));
    }

    [Fact]
    public async Task Recuperacao_de_senha_so_altera_a_conta_do_email_informado()
    {
        // B está logada e pede a recuperação da conta de A: o pedido fica com A, não com B.
        Assert.Equal(HttpStatusCode.OK, (await _api.B.PostAsJsonAsync("/api/Auth/esqueci-senha", new { email = "a@teste.local" })).StatusCode);
        var donos = await _api.ConsultarAsync("SELECT \"UsuarioId\" FROM recuperacoes_senha");
        Assert.Equal(_api.UsuarioA.Id.ToString(), Assert.Single(donos)[0]);

        var enviado = Assert.Single(_api.Emails.Enviados);
        Assert.Equal("a@teste.local", enviado.Para);
        var codigo = Regex.Match(enviado.Corpo, @"\b\d{6}\b").Value;
        const string novaSenha = "outra-senha-segura-1";

        // O código de A não serve para a conta de B.
        Assert.Equal(HttpStatusCode.BadRequest, (await _api.B.PostAsJsonAsync("/api/Auth/redefinir-senha",
            new { email = "b@teste.local", codigo, novaSenha })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _api.CreateClient().PostAsJsonAsync("/api/Auth/redefinir-senha",
            new { email = "a@teste.local", codigo, novaSenha })).StatusCode);

        async Task<HttpStatusCode> Entrar(string email, string senha) =>
            (await _api.CreateClient().PostAsJsonAsync("/api/Auth/login", new { email, senha })).StatusCode;
        Assert.Equal(HttpStatusCode.OK, await Entrar("a@teste.local", novaSenha));
        Assert.Equal(HttpStatusCode.OK, await Entrar("b@teste.local", AmbienteDeTeste.Senha));
        Assert.Equal(HttpStatusCode.Unauthorized, await Entrar("b@teste.local", novaSenha));
    }
}
