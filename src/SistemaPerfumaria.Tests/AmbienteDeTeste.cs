using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.Tests;

public class EmailFalso : IEmailServico
{
    public List<(string Para, string Corpo)> Enviados { get; } = new();

    public Task<bool> EnviarAsync(string para, string assunto, string corpo)
    {
        Enviados.Add((para, corpo));
        return Task.FromResult(true);
    }

    public ConcurrentQueue<MensagemEmail> Resumos { get; } = new();

    /// <summary>O que o provedor responde a cada resumo. Por padrão, aceita.</summary>
    public Func<MensagemEmail, Task<ResultadoEnvioEmail>> Responder { get; set; } =
        _ => Task.FromResult(new ResultadoEnvioEmail(StatusEnvioEmail.Enviado, "<id@brevo>"));

    public Task<ResultadoEnvioEmail> EnviarHtmlAsync(MensagemEmail mensagem)
    {
        Resumos.Enqueue(mensagem);
        return Responder(mensagem);
    }
}

public class RelogioFixo(DateTime agoraUtc) : TimeProvider
{
    public DateTime Agora { get; set; } = agoraUtc;
    public override DateTimeOffset GetUtcNow() => new(Agora, TimeSpan.Zero);

    /// <summary>Fuso do servidor. O do Render é UTC.</summary>
    public TimeZoneInfo FusoDoServidor { get; set; } = TimeZoneInfo.Utc;
    public override TimeZoneInfo LocalTimeZone => FusoDoServidor;
}

public record UsuarioFixo(int? Id) : IUsuarioAtual
{
    public string? Nome => null;
}

/// <summary>Ids de tudo o que um usuário cadastrou pela API.</summary>
public record Dados(
    int Marca, int Categoria, int Produto, int ProdutoLivre, int Cliente, int ClienteLivre, int VendaFiado,
    int Parcela, int Despesa, int Nota, int Pedido, int Movimentacao, Guid ChaveVenda, Guid ChavePagamento);

/// <summary>
/// Sobe a API real sobre um banco PostgreSQL novo, criado vazio e preenchido pelas migrations.
/// Só aceita servidor local e nunca apaga banco nenhum.
/// </summary>
public class AmbienteDeTeste : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string VariavelDeConexao = "PERFUMARIA_TESTES_PG";
    public const string Senha = "senha-de-teste-123";
    private const string ChaveJwt = "chave-usada-somente-nos-testes-0123456789";

    public string Conexao { get; private set; } = string.Empty;
    public EmailFalso Emails { get; } = new();
    public Usuario UsuarioA { get; private set; } = null!;
    public Usuario UsuarioB { get; private set; } = null!;
    public HttpClient A { get; private set; } = null!;
    public HttpClient B { get; private set; } = null!;
    public Dados DadosA { get; private set; } = null!;
    public Dados DadosB { get; private set; } = null!;

    /// <summary>Falso usa o e-mail simulado da própria API.</summary>
    protected virtual bool UsarEmailFalso => true;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Ambientes.Testing);
        builder.UseSetting("ConnectionStrings:ConexaoPadrao", Conexao);
        builder.UseSetting("Jwt:Key", ChaveJwt);
        builder.UseSetting("Jwt:Issuer", "testes");
        builder.UseSetting("Jwt:Audience", "testes");
        builder.UseSetting("Jwt:ExpiracaoMinutos", "60");
        // Ligado só nos testes que tratam dele, para não mexer nos dados dos outros.
        builder.UseSetting("Notificacoes:Habilitado", "false");
        builder.UseSetting("Autenticacao:PermitirCadastroPublico", "true");
        builder.UseSetting("Frontend:BaseUrl", "https://perfumaria.teste");
        if (UsarEmailFalso)
            builder.ConfigureServices(servicos =>
                servicos.Replace(ServiceDescriptor.Singleton<IEmailServico>(Emails)));
    }

    public async Task InitializeAsync()
    {
        Conexao = await NovoBancoAsync();

        await using (var contexto = CriarContexto(null))
            await contexto.Database.MigrateAsync();

        using (var escopo = Services.CreateScope())
        {
            var hash = escopo.ServiceProvider.GetRequiredService<IHashSenhaServico>();
            var contexto = escopo.ServiceProvider.GetRequiredService<AppDbContext>();
            UsuarioA = new Usuario { Nome = "Dona A", Email = "a@teste.local", SenhaHash = hash.GerarHash(Senha), EmailVerificado = true };
            UsuarioB = new Usuario { Nome = "Dona B", Email = "b@teste.local", SenhaHash = hash.GerarHash(Senha), EmailVerificado = true };
            contexto.Usuarios.Add(UsuarioA);
            contexto.Usuarios.Add(UsuarioB);
            await contexto.SaveChangesAsync();
        }

        A = ClienteCom(UsuarioA);
        B = ClienteCom(UsuarioB);
        DadosA = await PreencherAsync(A, "Exclusivo-A");
        DadosB = await PreencherAsync(B, "Exclusivo-B");
    }

    Task IAsyncLifetime.DisposeAsync() => base.DisposeAsync().AsTask();

    /// <summary>Cria um banco vazio e devolve a conexão.</summary>
    public static async Task<string> NovoBancoAsync()
    {
        var servidor = Environment.GetEnvironmentVariable(VariavelDeConexao);
        if (string.IsNullOrWhiteSpace(servidor))
            throw new InvalidOperationException(
                $"Defina {VariavelDeConexao} com um PostgreSQL local, por exemplo: " +
                "Host=localhost;Port=5432;Username=postgres;Password=...");

        var conexao = new NpgsqlConnectionStringBuilder(servidor);
        if (conexao.Host is not ("localhost" or "127.0.0.1" or "::1"))
            throw new InvalidOperationException("Os testes só rodam em um PostgreSQL local, nunca em produção.");

        conexao.Database = "postgres";
        var banco = $"perfumaria_teste_{Guid.NewGuid():N}";
        await using (var administracao = new NpgsqlConnection(conexao.ConnectionString))
        {
            await administracao.OpenAsync();
            await using var comando = new NpgsqlCommand($"CREATE DATABASE {banco}", administracao);
            await comando.ExecuteNonQueryAsync();
        }

        conexao.Database = banco;
        return conexao.ConnectionString;
    }

    public AppDbContext CriarContexto(int? usuarioId, params IInterceptor[] interceptadores) =>
        CriarContexto(Conexao, usuarioId, interceptadores);

    public static AppDbContext CriarContexto(string conexao, int? usuarioId, params IInterceptor[] interceptadores) =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(conexao).AddInterceptors(interceptadores).Options,
            new UsuarioFixo(usuarioId));

    /// <summary>Conta nova e vazia, para um teste não depender do outro.</summary>
    public async Task<Usuario> NovoUsuarioAsync(bool ativo = true, string? email = null, string? nome = null)
    {
        var codigo = Guid.NewGuid().ToString("N");
        await using var contexto = CriarContexto(null);
        var usuario = new Usuario
        {
            Nome = nome ?? codigo, Email = email ?? $"{codigo}@teste.local", SenhaHash = "x", Ativo = ativo,
            EmailVerificado = true
        };
        contexto.Usuarios.Add(usuario);
        await contexto.SaveChangesAsync();
        return usuario;
    }

    public HttpClient ClienteCom(Usuario usuario)
    {
        var token = new JwtSecurityToken(
            "testes", "testes",
            new[] { new Claim("sub", usuario.Id.ToString()), new Claim("name", usuario.Nome) },
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(ChaveJwt)), SecurityAlgorithms.HmacSha256));
        return ClienteCom(new JwtSecurityTokenHandler().WriteToken(token));
    }

    public HttpClient ClienteCom(string token)
    {
        var cliente = CreateClient();
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return cliente;
    }

    public Task<List<string[]>> ConsultarAsync(string sql) => ConsultarAsync(Conexao, sql);

    public static async Task<List<string[]>> ConsultarAsync(string banco, string sql)
    {
        await using var conexao = new NpgsqlConnection(banco);
        await conexao.OpenAsync();
        await using var comando = new NpgsqlCommand(sql, conexao);
        await using var leitor = await comando.ExecuteReaderAsync();
        var linhas = new List<string[]>();
        while (await leitor.ReadAsync())
            linhas.Add(Enumerable.Range(0, leitor.FieldCount).Select(i => leitor.GetValue(i).ToString()!).ToArray());
        return linhas;
    }

    public static async Task<JsonElement> CriarAsync(HttpClient cliente, string rota, object corpo)
    {
        var resposta = await cliente.PostAsJsonAsync($"/api/{rota}", corpo);
        var texto = await resposta.Content.ReadAsStringAsync();
        Assert.True(resposta.IsSuccessStatusCode, $"POST {rota}: {(int)resposta.StatusCode} {texto}");
        return JsonSerializer.Deserialize<JsonElement>(texto);
    }

    public static int Id(JsonElement json) => json.GetProperty("id").GetInt32();

    public static MultipartFormDataContent Foto()
    {
        var arquivo = new ByteArrayContent(new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 1, 2, 3 });
        return new MultipartFormDataContent { { arquivo, "arquivo", "foto.jpg" } };
    }

    /// <summary>Cadastra um registro em cada módulo. Todos os textos levam a marca do dono.</summary>
    private static async Task<Dados> PreencherAsync(HttpClient c, string dono)
    {
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-3));
        var marca = Id(await CriarAsync(c, "Marcas", new { nome = $"Marca {dono}", percentualDesconto = 30, prazoPagamentoDias = 21 }));
        var categoria = Id(await CriarAsync(c, "Categorias", new { nome = $"Categoria {dono}" }));
        var produto = Id(await CriarAsync(c, "Produtos", new
        {
            nome = $"Produto {dono}", marcaId = marca, categoriaId = categoria,
            precoCusto = 10, precoVenda = 100, quantidadeInicial = 3
        }));
        // Sem movimentação: é o que a API permite excluir.
        var produtoLivre = Id(await CriarAsync(c, "Produtos", new { nome = $"Livre {dono}", precoCusto = 1, precoVenda = 2 }));
        var cliente = Id(await CriarAsync(c, "Clientes", new { nome = $"Cliente {dono}", telefone = "11999990000" }));
        var clienteLivre = Id(await CriarAsync(c, "Clientes", new { nome = $"Avulso {dono}", telefone = "11999990001" }));

        foreach (var foto in new[] { $"produto/{produto}", $"marca/{marca}" })
            Assert.True((await c.PutAsync($"/api/Imagens/{foto}", Foto())).IsSuccessStatusCode);

        var chaveVenda = Guid.NewGuid();
        var venda = await CriarAsync(c, "Vendas", new
        {
            chaveIdempotencia = chaveVenda, clienteId = cliente, tipo = 2, quantidadeParcelas = 2,
            dataPrimeiroVencimento = hoje.AddDays(5), itens = new[] { new { produtoId = produto, quantidade = 1 } }
        });
        var parcela = Id(venda.GetProperty("parcelas")[0]);
        var chavePagamento = Guid.NewGuid();
        await CriarAsync(c, $"Parcelas/{parcela}/pagamentos", new { chaveIdempotencia = chavePagamento, valor = 7, formaPagamento = 2 });

        var despesa = Id(await CriarAsync(c, "Despesas", new { descricao = $"Despesa {dono}", valor = 5 }));
        var nota = Id(await CriarAsync(c, "Notas", new { topico = $"Nota {dono}", clienteId = cliente }));
        var pedido = Id(await CriarAsync(c, "PedidosCompra", new
        {
            marcaId = marca, modalidade = 1, itens = new[] { new { produtoId = produto, quantidade = 1, precoRevista = 20 } }
        }));
        // Pré-pago: cria também a despesa ligada ao pedido.
        await CriarAsync(c, "PedidosCompra", new
        {
            marcaId = marca, modalidade = 2, itens = new[] { new { produtoId = produto, quantidade = 1, precoRevista = 20 } }
        });
        var movimentacao = Id(await CriarAsync(c, "Estoque/ajuste", new
        {
            produtoId = produto, quantidadeContada = 1, observacao = $"Ajuste {dono}"
        }));
        var configuracao = await c.PutAsJsonAsync("/api/Configuracoes", new { nomeEstabelecimento = $"Loja {dono}" });
        Assert.True(configuracao.IsSuccessStatusCode);

        return new Dados(marca, categoria, produto, produtoLivre, cliente, clienteLivre, Id(venda), parcela,
            despesa, nota, pedido, movimentacao, chaveVenda, chavePagamento);
    }
}
