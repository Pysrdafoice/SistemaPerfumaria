using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.Tests;

/// <summary>Usuário B tentando alcançar, pela API, o que é do usuário A.</summary>
public class IsolamentoPorUsuarioTests : IClassFixture<AmbienteDeTeste>
{
    private readonly AmbienteDeTeste _api;

    public IsolamentoPorUsuarioTests(AmbienteDeTeste api) => _api = api;

    private static readonly DateOnly Hoje = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-3));

    private static object Produto(string nome, int? marcaId = null, int? categoriaId = null) =>
        new { nome, marcaId, categoriaId, precoCusto = 1, precoVenda = 2 };

    private static object Venda(int produtoId, int? clienteId = null) => new
    {
        chaveIdempotencia = Guid.NewGuid(), clienteId, tipo = 1, formaPagamento = 1,
        itens = new[] { new { produtoId, quantidade = 1 } }
    };

    private static object Pedido(int marcaId, int produtoId) => new
    {
        marcaId, modalidade = 1, percentualDesconto = 10, dataVencimento = Hoje.AddDays(9),
        itens = new[] { new { produtoId, quantidade = 1, precoRevista = 9 } }
    };

    private static async Task EsperarAsync(HttpStatusCode esperado, HttpResponseMessage resposta, string caso)
    {
        var corpo = await resposta.Content.ReadAsStringAsync();
        Assert.True(resposta.StatusCode == esperado, $"{caso}: esperado {(int)esperado}, veio {(int)resposta.StatusCode} {corpo}");
        Assert.DoesNotContain("Exclusivo-A", corpo);
    }

    /// <summary>Retrato de todas as linhas de A no banco, para provar que nada mudou.</summary>
    private async Task<string> RetratoDeAAsync()
    {
        var tabelas = await _api.ConsultarAsync(
            "SELECT table_name FROM information_schema.columns WHERE table_schema='public' AND column_name='UsuarioId' ORDER BY 1");
        var partes = new List<string>();
        foreach (var tabela in tabelas)
            partes.Add((await _api.ConsultarAsync(
                $"SELECT coalesce(string_agg(t::text, '|' ORDER BY t.\"Id\"), '') FROM \"{tabela[0]}\" t WHERE \"UsuarioId\" = {_api.UsuarioA.Id}"))[0][0]);
        return string.Join("\n", partes);
    }

    [Fact]
    public async Task Registro_de_outro_usuario_retorna_404_em_toda_rota_com_id_e_nada_muda()
    {
        var a = _api.DadosA;
        var antes = await RetratoDeAAsync();

        foreach (var rota in new[]
        {
            $"Marcas/{a.Marca}", $"Categorias/{a.Categoria}", $"Produtos/{a.Produto}", $"Clientes/{a.Cliente}",
            $"Vendas/{a.VendaFiado}", $"Parcelas/{a.Parcela}", $"Despesas/{a.Despesa}", $"PedidosCompra/{a.Pedido}",
            $"Estoque/movimentacoes/{a.Movimentacao}", $"Imagens/produto/{a.Produto}", $"Imagens/marca/{a.Marca}"
        })
        {
            // Controle: para a dona, a mesma rota funciona.
            Assert.Equal(HttpStatusCode.OK, (await _api.A.GetAsync($"/api/{rota}")).StatusCode);
            await EsperarAsync(HttpStatusCode.NotFound, await _api.B.GetAsync($"/api/{rota}"), $"GET {rota}");
        }

        foreach (var (rota, corpo) in new (string, object)[]
        {
            ($"Marcas/{a.Marca}", new { nome = "Invadida" }),
            ($"Categorias/{a.Categoria}", new { nome = "Invadida" }),
            ($"Produtos/{a.Produto}", Produto("Invadido")),
            ($"Clientes/{a.Cliente}", new { nome = "Invadido", telefone = "11988887777" }),
            ($"Despesas/{a.Despesa}", new { descricao = "Invadida", valor = 1 }),
            ($"Notas/{a.Nota}", new { topico = "Invadida" })
        })
            await EsperarAsync(HttpStatusCode.NotFound, await _api.B.PutAsJsonAsync($"/api/{rota}", corpo), $"PUT {rota}");

        foreach (var tipo in new[] { $"produto/{a.Produto}", $"marca/{a.Marca}" })
            await EsperarAsync(HttpStatusCode.NotFound,
                await _api.B.PutAsync($"/api/Imagens/{tipo}", AmbienteDeTeste.Foto()), $"PUT Imagens/{tipo}");

        foreach (var rota in new[]
        {
            $"Marcas/{a.Marca}", $"Categorias/{a.Categoria}", $"Produtos/{a.ProdutoLivre}", $"Clientes/{a.ClienteLivre}",
            $"Despesas/{a.Despesa}", $"Notas/{a.Nota}", $"Imagens/produto/{a.Produto}", $"Imagens/marca/{a.Marca}"
        })
            await EsperarAsync(HttpStatusCode.NotFound, await _api.B.DeleteAsync($"/api/{rota}"), $"DELETE {rota}");

        foreach (var (rota, corpo) in new (string, object)[]
        {
            ($"Vendas/{a.VendaFiado}/cancelar", new { motivo = "invasão" }),
            ($"Parcelas/{a.Parcela}/pagamentos", new { chaveIdempotencia = Guid.NewGuid(), valor = 1, formaPagamento = 1 }),
            ($"PedidosCompra/{a.Pedido}/pagar", new { })
        })
            await EsperarAsync(HttpStatusCode.NotFound, await _api.B.PostAsJsonAsync($"/api/{rota}", corpo), $"POST {rota}");

        Assert.Equal(antes, await RetratoDeAAsync());
    }

    [Fact]
    public async Task Registro_de_outro_usuario_nao_pode_ser_referenciado_no_corpo()
    {
        var a = _api.DadosA;
        var b = _api.DadosB;
        var antes = await RetratoDeAAsync();

        foreach (var (caso, rota, corpo) in new (string, string, object)[]
        {
            ("produto com marca de A", "Produtos", Produto("X", marcaId: a.Marca)),
            ("produto com categoria de A", "Produtos", Produto("X", categoriaId: a.Categoria)),
            ("venda com cliente de A", "Vendas", Venda(b.Produto, a.Cliente)),
            ("venda com produto de A", "Vendas", Venda(a.Produto)),
            ("nota com cliente de A", "Notas", new { topico = "X", clienteId = a.Cliente }),
            ("pedido com marca de A", "PedidosCompra", Pedido(a.Marca, b.Produto)),
            ("pedido com produto de A", "PedidosCompra", Pedido(b.Marca, a.Produto)),
            ("entrada em produto de A", "Estoque/entrada", new { produtoId = a.Produto, quantidade = 1 }),
            ("saída de produto de A", "Estoque/saida", new { produtoId = a.Produto, quantidade = 1 }),
            ("ajuste em produto de A", "Estoque/ajuste", new { produtoId = a.Produto, quantidadeContada = 50, observacao = "x" })
        })
            await EsperarAsync(HttpStatusCode.NotFound, await _api.B.PostAsJsonAsync($"/api/{rota}", corpo), caso);

        await EsperarAsync(HttpStatusCode.NotFound,
            await _api.B.PutAsJsonAsync($"/api/Produtos/{b.ProdutoLivre}", Produto("X", marcaId: a.Marca)), "editar produto com marca de A");
        await EsperarAsync(HttpStatusCode.NotFound,
            await _api.B.PutAsJsonAsync($"/api/Notas/{b.Nota}", new { topico = "X", clienteId = a.Cliente }), "editar nota com cliente de A");

        Assert.Equal(antes, await RetratoDeAAsync());
    }

    [Theory]
    [InlineData("Marcas")]
    [InlineData("Categorias")]
    [InlineData("Produtos")]
    [InlineData("Produtos?busca=Exclusivo")]
    [InlineData("Clientes")]
    [InlineData("Clientes?busca=Exclusivo")]
    [InlineData("Vendas")]
    [InlineData("Parcelas")]
    [InlineData("Despesas")]
    [InlineData("Notas")]
    [InlineData("PedidosCompra")]
    [InlineData("Estoque/movimentacoes")]
    [InlineData("Estoque/alertas")]
    [InlineData("Configuracoes")]
    [InlineData("Auditoria", "Dona A", "Dona B")]
    [InlineData("Painel/ranking-clientes")]
    [InlineData("Painel/vendas-por-grupo")]
    [InlineData("Financeiro/lancamentos")]
    [InlineData("Acertos/mensal")]
    public async Task Listas_e_relatorios_mostram_so_os_dados_de_quem_pediu(
        string rota, string deA = "Exclusivo-A", string deB = "Exclusivo-B")
    {
        var respostaA = await _api.A.GetStringAsync($"/api/{rota}");
        var respostaB = await _api.B.GetStringAsync($"/api/{rota}");

        Assert.Contains(deA, respostaA);
        Assert.DoesNotContain(deB, respostaA);
        Assert.Contains(deB, respostaB);
        Assert.DoesNotContain(deA, respostaB);
    }

    [Fact]
    public async Task Filtrar_lista_pelo_id_de_outro_usuario_devolve_vazio()
    {
        var a = _api.DadosA;
        foreach (var rota in new[]
        {
            $"Vendas?clienteId={a.Cliente}", $"Parcelas?clienteId={a.Cliente}", $"Notas?clienteId={a.Cliente}",
            $"Produtos?marcaId={a.Marca}", $"Produtos?categoriaId={a.Categoria}", $"PedidosCompra?marcaId={a.Marca}",
            $"Estoque/movimentacoes?produtoId={a.Produto}", $"Auditoria?entidade=Produto&entidadeId={a.Produto}"
        })
        {
            Assert.NotEqual("[]", await _api.A.GetStringAsync($"/api/{rota}"));
            Assert.Equal("[]", await _api.B.GetStringAsync($"/api/{rota}"));
        }
    }

    [Fact]
    public async Task Totais_do_financeiro_nao_somam_dados_de_outro_usuario()
    {
        var novo = await NovoUsuarioAsync("financeiro");
        foreach (var rota in new[] { "resumo", "extrato" })
        {
            var json = JsonSerializer.Deserialize<JsonElement>(await novo.GetStringAsync($"/api/Financeiro/{rota}"));
            foreach (var periodo in json.ValueKind == JsonValueKind.Array ? json.EnumerateArray().ToList() : new() { json })
                foreach (var campo in new[] { "faturamento", "despesas", "totalVendido", "quantidadeVendas" })
                    Assert.Equal(0m, periodo.GetProperty(campo).GetDecimal());
        }

        var resumoDeA = JsonSerializer.Deserialize<JsonElement>(await _api.A.GetStringAsync("/api/Financeiro/resumo"));
        Assert.Equal(7m, resumoDeA.GetProperty("faturamento").GetDecimal());
        Assert.Equal(93m, resumoDeA.GetProperty("contasAReceber").GetDecimal());
    }

    [Fact]
    public async Task UsuarioId_enviado_no_corpo_na_query_ou_no_cabecalho_e_ignorado()
    {
        var novo = await NovoUsuarioAsync("forjado");
        var idDeA = _api.UsuarioA.Id;

        var pedido = new HttpRequestMessage(HttpMethod.Post, $"/api/Clientes?usuarioId={idDeA}")
        {
            Content = JsonContent.Create(new { nome = "Forjado", telefone = "11999990000", usuarioId = idDeA })
        };
        pedido.Headers.Add("UsuarioId", idDeA.ToString());
        Assert.Equal(HttpStatusCode.Created, (await novo.SendAsync(pedido)).StatusCode);

        Assert.DoesNotContain("Forjado", await _api.A.GetStringAsync("/api/Clientes"));
        var lista = await novo.GetStringAsync($"/api/Clientes?usuarioId={idDeA}");
        Assert.Contains("Forjado", lista);
        Assert.DoesNotContain("Exclusivo-A", lista);
    }

    [Fact]
    public async Task Nomes_e_chaves_iguais_convivem_entre_usuarios_mas_nao_no_mesmo()
    {
        var novo = await NovoUsuarioAsync("repetido");
        foreach (var rota in new[] { "Marcas", "Categorias" })
        {
            var corpo = new { nome = rota == "Marcas" ? "Marca Exclusivo-A" : "Categoria Exclusivo-A" };
            await AmbienteDeTeste.CriarAsync(novo, rota, corpo);
            Assert.Equal(HttpStatusCode.BadRequest, (await novo.PostAsJsonAsync($"/api/{rota}", corpo)).StatusCode);
        }

        // A chave usada por A não devolve a venda nem o pagamento de A: cria os do próprio usuário.
        var produto = AmbienteDeTeste.Id(await AmbienteDeTeste.CriarAsync(novo, "Produtos",
            new { nome = "P", precoCusto = 1, precoVenda = 50, quantidadeInicial = 5 }));
        var cliente = AmbienteDeTeste.Id(await AmbienteDeTeste.CriarAsync(novo, "Clientes", new { nome = "C", telefone = "11999990000" }));
        var corpoVenda = new
        {
            chaveIdempotencia = _api.DadosA.ChaveVenda, clienteId = cliente, tipo = 2, quantidadeParcelas = 1,
            dataPrimeiroVencimento = Hoje, itens = new[] { new { produtoId = produto, quantidade = 1 } }
        };
        var venda = await AmbienteDeTeste.CriarAsync(novo, "Vendas", corpoVenda);
        Assert.NotEqual(_api.DadosA.VendaFiado, AmbienteDeTeste.Id(venda));
        Assert.Equal(AmbienteDeTeste.Id(venda), AmbienteDeTeste.Id(await AmbienteDeTeste.CriarAsync(novo, "Vendas", corpoVenda)));

        var parcela = AmbienteDeTeste.Id(venda.GetProperty("parcelas")[0]);
        var paga = await AmbienteDeTeste.CriarAsync(novo, $"Parcelas/{parcela}/pagamentos",
            new { chaveIdempotencia = _api.DadosA.ChavePagamento, valor = 50, formaPagamento = 1 });
        Assert.Equal(parcela, AmbienteDeTeste.Id(paga));
        Assert.Equal(50m, paga.GetProperty("valorPago").GetDecimal());
    }

    [Fact]
    public async Task Conflito_com_dados_existentes_retorna_400_com_a_mensagem()
    {
        var a = _api.DadosA;
        var pedidos = await _api.A.GetFromJsonAsync<JsonElement>("/api/PedidosCompra");
        var pedidoPago = pedidos.EnumerateArray().Single(p => p.GetProperty("situacao").GetInt32() == 2);
        var despesas = await _api.A.GetFromJsonAsync<JsonElement>("/api/Despesas");
        var despesaDoPedido = despesas.EnumerateArray().Single(d => AmbienteDeTeste.Id(d) != a.Despesa);

        // Excluir o que está em uso ou veio de um pedido.
        foreach (var rota in new[]
        {
            $"Marcas/{a.Marca}", $"Categorias/{a.Categoria}", $"Produtos/{a.Produto}", $"Clientes/{a.Cliente}",
            $"Despesas/{AmbienteDeTeste.Id(despesaDoPedido)}"
        })
            Assert.Equal((rota, HttpStatusCode.BadRequest), (rota, (await _api.A.DeleteAsync($"/api/{rota}")).StatusCode));

        Assert.Equal(HttpStatusCode.BadRequest,
            (await _api.A.PostAsJsonAsync($"/api/PedidosCompra/{AmbienteDeTeste.Id(pedidoPago)}/pagar", new { })).StatusCode);

        // A mensagem para a tela continua no campo detail.
        var repetida = await _api.A.PostAsJsonAsync("/api/Marcas", new { nome = "Marca Exclusivo-A" });
        Assert.Equal(HttpStatusCode.BadRequest, repetida.StatusCode);
        Assert.Contains("Já existe uma marca",
            (await repetida.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("detail").GetString());

        Assert.Equal(HttpStatusCode.BadRequest, (await _api.A.PostAsJsonAsync("/api/Estoque/saida",
            new { produtoId = a.Produto, quantidade = 9999 })).StatusCode);
    }

    [Fact]
    public async Task Dono_consegue_pagar_boleto_cancelar_venda_e_movimentar_o_estoque()
    {
        var novo = await NovoUsuarioAsync("operacoes");
        var marca = AmbienteDeTeste.Id(await AmbienteDeTeste.CriarAsync(novo, "Marcas", new { nome = "M" }));
        var produto = AmbienteDeTeste.Id(await AmbienteDeTeste.CriarAsync(novo, "Produtos",
            new { nome = "P", marcaId = marca, precoCusto = 1, precoVenda = 50, quantidadeInicial = 5 }));
        var cliente = AmbienteDeTeste.Id(await AmbienteDeTeste.CriarAsync(novo, "Clientes", new { nome = "C", telefone = "11999990000" }));

        // Pagar liga uma despesa nova a um pedido que já existe: os dois precisam ter o mesmo dono.
        var pedido = AmbienteDeTeste.Id(await AmbienteDeTeste.CriarAsync(novo, "PedidosCompra", Pedido(marca, produto)));
        var pago = await AmbienteDeTeste.CriarAsync(novo, $"PedidosCompra/{pedido}/pagar",
            new { dataPagamento = Hoje, valorMulta = 2, valorJuros = 1 });
        Assert.Equal(2, pago.GetProperty("situacao").GetInt32());
        var despesas = await novo.GetFromJsonAsync<JsonElement>("/api/Despesas");
        Assert.Equal(pago.GetProperty("valorTotal").GetDecimal(),
            Assert.Single(despesas.EnumerateArray()).GetProperty("valor").GetDecimal());

        var venda = AmbienteDeTeste.Id(await AmbienteDeTeste.CriarAsync(novo, "Vendas", new
        {
            chaveIdempotencia = Guid.NewGuid(), clienteId = cliente, tipo = 2, quantidadeParcelas = 1,
            dataPrimeiroVencimento = Hoje, itens = new[] { new { produtoId = produto, quantidade = 2 } }
        }));
        var cancelada = await AmbienteDeTeste.CriarAsync(novo, $"Vendas/{venda}/cancelar", new { motivo = "teste" });
        Assert.Equal(3, cancelada.GetProperty("situacao").GetInt32());

        await AmbienteDeTeste.CriarAsync(novo, "Estoque/entrada", new { produtoId = produto, quantidade = 4 });
        var saida = await AmbienteDeTeste.CriarAsync(novo, "Estoque/saida", new { produtoId = produto, quantidade = 3 });
        // 5 iniciais + 1 do pedido - 2 da venda + 2 do cancelamento + 4 - 3
        Assert.Equal(7, saida.GetProperty("quantidadePosterior").GetInt32());
    }

    [Fact]
    public async Task Dono_consegue_tirar_marca_categoria_e_cliente_dos_proprios_registros()
    {
        // Relacionamento opcional com chave composta: limpar a referência não pode mexer no dono.
        var novo = await NovoUsuarioAsync("opcional");
        var marca = AmbienteDeTeste.Id(await AmbienteDeTeste.CriarAsync(novo, "Marcas", new { nome = "M" }));
        var categoria = AmbienteDeTeste.Id(await AmbienteDeTeste.CriarAsync(novo, "Categorias", new { nome = "C" }));
        var produto = AmbienteDeTeste.Id(await AmbienteDeTeste.CriarAsync(novo, "Produtos", Produto("P", marca, categoria)));
        Assert.True((await novo.PutAsync($"/api/Imagens/produto/{produto}", AmbienteDeTeste.Foto())).IsSuccessStatusCode);

        var resposta = await novo.PutAsJsonAsync($"/api/Produtos/{produto}", Produto("P"));
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var json = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(JsonValueKind.Null, json.GetProperty("marcaId").ValueKind);

        var cliente = AmbienteDeTeste.Id(await AmbienteDeTeste.CriarAsync(novo, "Clientes", new { nome = "C", telefone = "11999990000" }));
        var nota = AmbienteDeTeste.Id(await AmbienteDeTeste.CriarAsync(novo, "Notas", new { topico = "N", clienteId = cliente }));
        Assert.Equal(HttpStatusCode.OK, (await novo.PutAsJsonAsync($"/api/Notas/{nota}", new { topico = "N" })).StatusCode);

        foreach (var rota in new[] { $"Produtos/{produto}", $"Marcas/{marca}", $"Categorias/{categoria}", $"Notas/{nota}", $"Clientes/{cliente}" })
            Assert.Equal(HttpStatusCode.NoContent, (await novo.DeleteAsync($"/api/{rota}")).StatusCode);
    }

    [Fact]
    public async Task Foto_exige_login_e_a_copia_do_navegador_nao_serve_para_outro_usuario()
    {
        var rota = $"/api/Imagens/produto/{_api.DadosA.Produto}";
        Assert.Equal(HttpStatusCode.Unauthorized, (await _api.CreateClient().GetAsync(rota)).StatusCode);

        var foto = await _api.A.GetAsync(rota);
        Assert.True(foto.Headers.CacheControl!.Private);
        Assert.True(foto.Headers.CacheControl.NoCache);
        Assert.Contains("Authorization", foto.Headers.Vary);

        async Task<HttpStatusCode> Revalidar(HttpClient cliente)
        {
            var pedido = new HttpRequestMessage(HttpMethod.Get, rota);
            pedido.Headers.IfNoneMatch.Add(new EntityTagHeaderValue(foto.Headers.ETag!.Tag));
            return (await cliente.SendAsync(pedido)).StatusCode;
        }

        Assert.Equal(HttpStatusCode.NotModified, await Revalidar(_api.A));
        Assert.Equal(HttpStatusCode.NotFound, await Revalidar(_api.B));
    }

    private async Task<HttpClient> NovoUsuarioAsync(string nome)
    {
        await using var contexto = _api.CriarContexto(null);
        var usuario = new Usuario { Nome = nome, Email = $"{nome}@teste.local", SenhaHash = "x" };
        contexto.Usuarios.Add(usuario);
        await contexto.SaveChangesAsync();
        return _api.ClienteCom(usuario);
    }
}
