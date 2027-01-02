using System.Data.Common;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Repositorio;
using SistemaPerfumaria.API.Servicos;
using SistemaPerfumaria.Infraestrutura.Dados;
using Xunit.Abstractions;

namespace SistemaPerfumaria.Tests;

/// <summary>Regras automáticas e rotas de notificações. Cada teste usa uma conta nova.</summary>
public class NotificacoesTests : IClassFixture<AmbienteDeTeste>
{
    private static readonly DateOnly Hoje = new(2027, 6, 15);

    private readonly AmbienteDeTeste _api;
    private readonly ITestOutputHelper _saida;

    public NotificacoesTests(AmbienteDeTeste api, ITestOutputHelper saida) => (_api, _saida) = (api, saida);

    // Meio-dia na Bahia.
    private static DateTime MeioDia(DateOnly dia) => dia.ToDateTime(new TimeOnly(15, 0), DateTimeKind.Utc);

    private Task<Usuario> NovoUsuarioAsync() => _api.NovoUsuarioAsync();

    private static NotificacaoServico Servico(AppDbContext contexto, DateTime agora) =>
        new(new NotificacaoRepositorio(contexto), new UnidadeDeTrabalho(contexto), new RelogioFixo(agora));

    private static GeradorNotificacaoServico Gerador(AppDbContext contexto, int? usuarioId, DateTime agora) =>
        new(new PendenciaRepositorio(contexto), Servico(contexto, agora),
            new ConfiguracaoNotificacaoRepositorio(contexto), new UsuarioFixo(usuarioId),
            Options.Create(new NotificacaoOptions()), new RelogioFixo(agora), NullLogger<GeradorNotificacaoServico>.Instance);

    private async Task<ResultadoSincronizacao> GerarAsync(
        Usuario usuario, DateTime agora, Func<IGeradorNotificacaoServico, Task<ResultadoSincronizacao>>? qual = null)
    {
        await using var contexto = _api.CriarContexto(usuario.Id);
        var gerador = Gerador(contexto, usuario.Id, agora);
        return await (qual is null ? gerador.GerarTodasAsync() : qual(gerador));
    }

    private Task<ResultadoSincronizacao> GerarAsync(Usuario usuario, DateOnly? dia = null) =>
        GerarAsync(usuario, MeioDia(dia ?? Hoje));

    private async Task<T> GravarAsync<T>(Usuario usuario, T entidade) where T : class
    {
        await using var contexto = _api.CriarContexto(usuario.Id);
        contexto.Add(entidade);
        await contexto.SaveChangesAsync();
        return entidade;
    }

    private async Task AlterarAsync<T>(Usuario usuario, int id, Action<T> alterar) where T : EntidadeDeUsuarioBase
    {
        await using var contexto = _api.CriarContexto(usuario.Id);
        alterar(await contexto.Set<T>().SingleAsync(e => e.Id == id));
        await contexto.SaveChangesAsync();
    }

    private async Task<List<Notificacao>> ListarAsync(Usuario usuario)
    {
        await using var contexto = _api.CriarContexto(usuario.Id);
        return await contexto.Notificacoes.AsNoTracking().OrderBy(n => n.Id).ToListAsync();
    }

    private Task<Produto> ProdutoAsync(Usuario u, int quantidade, string nome = "Kaiak") =>
        GravarAsync(u, new Produto { Nome = nome, QuantidadeEstoque = quantidade });

    private async Task<PedidoCompra> BoletoAsync(Usuario u, DateOnly vencimento)
    {
        // Com estoque folgado, para só o boleto gerar aviso.
        var produto = await ProdutoAsync(u, 50, $"P{Guid.NewGuid():N}");
        var marca = await GravarAsync(u, new Marca { Nome = $"Avon{Guid.NewGuid():N}"[..12] });
        return await GravarAsync(u, new PedidoCompra
        {
            UsuarioId = u.Id, MarcaId = marca.Id, DataFaturamento = vencimento.AddDays(-21), DataVencimento = vencimento,
            Modalidade = ModalidadePagamentoCompra.PosPago,
            Itens =
            {
                new ItemPedidoCompra { UsuarioId = u.Id, ProdutoId = produto.Id, Quantidade = 100, CustoUnitario = 12.5m },
                new ItemPedidoCompra { UsuarioId = u.Id, ProdutoId = produto.Id, Quantidade = 1, CustoUnitario = 0.5m }
            }
        });
    }

    private async Task<Parcela> ParcelaAsync(Usuario u, DateOnly vencimento, decimal valor = 100)
    {
        var cliente = await GravarAsync(u, new Cliente { Nome = "Maria", Telefone = "71999990000" });
        var venda = await GravarAsync(u, new Venda
        {
            UsuarioId = u.Id, ClienteId = cliente.Id, ChaveIdempotencia = Guid.NewGuid(), Tipo = TipoVenda.Fiado, ValorTotal = valor,
            Parcelas = { new Parcela { UsuarioId = u.Id, Numero = 1, Valor = valor, DataVencimento = vencimento } }
        });
        return venda.Parcelas.Single();
    }

    [Theory]
    [InlineData(4, null)]
    [InlineData(3, TipoNotificacao.BoletoAVencer)]
    [InlineData(0, TipoNotificacao.BoletoAVencer)]
    [InlineData(-1, TipoNotificacao.BoletoVencido)]
    public async Task Boleto_avisa_de_tres_dias_antes_ate_depois_do_vencimento(int dias, TipoNotificacao? esperado)
    {
        var u = await NovoUsuarioAsync();
        var pedido = await BoletoAsync(u, Hoje.AddDays(dias));
        await GerarAsync(u);

        var avisos = await ListarAsync(u);
        if (esperado is null)
        {
            Assert.Empty(avisos);
            return;
        }

        var aviso = Assert.Single(avisos);
        Assert.Equal(esperado, aviso.Tipo);
        Assert.Equal(pedido.Id, aviso.ReferenciaId);
        Assert.Equal(dias < 0 ? PrioridadeNotificacao.Urgente : PrioridadeNotificacao.Atencao, aviso.Prioridade);
        Assert.Contains(Hoje.AddDays(dias).ToString("dd'/'MM'/'yyyy"), aviso.Mensagem);
        if (dias >= 0)
            Assert.Contains("no valor de R$ 1.250,50,", aviso.Mensagem);
    }

    [Fact]
    public async Task Boleto_que_vence_troca_o_aviso_e_ao_ser_pago_resolve_sem_apagar_o_historico()
    {
        var u = await NovoUsuarioAsync();
        var pedido = await BoletoAsync(u, Hoje);
        await GerarAsync(u);
        Assert.Equal(new ResultadoSincronizacao(1, 0, 1), await GerarAsync(u, Hoje.AddDays(1)));

        await AlterarAsync<PedidoCompra>(u, pedido.Id, p => p.Situacao = SituacaoPedidoCompra.Pago);
        Assert.Equal(new ResultadoSincronizacao(0, 0, 1), await GerarAsync(u, Hoje.AddDays(2)));

        var avisos = await ListarAsync(u);
        Assert.Equal(new[] { TipoNotificacao.BoletoAVencer, TipoNotificacao.BoletoVencido }, avisos.Select(a => a.Tipo));
        Assert.All(avisos, a => Assert.True(a.Resolvida));
        Assert.Equal(MeioDia(Hoje.AddDays(1)), avisos[0].DataResolucao);
        Assert.Equal(MeioDia(Hoje.AddDays(2)), avisos[1].DataResolucao);
    }

    /// <summary>A nova data vale na verificação seguinte, para boletos e parcelas.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Mudar_o_vencimento_atualiza_troca_ou_resolve_o_aviso(bool boleto)
    {
        var u = await NovoUsuarioAsync();
        var id = boleto ? (await BoletoAsync(u, Hoje.AddDays(1))).Id : (await ParcelaAsync(u, Hoje.AddDays(1))).Id;
        var (proximo, vencido) = boleto
            ? (TipoNotificacao.BoletoAVencer, TipoNotificacao.BoletoVencido)
            : (TipoNotificacao.ClienteAPagar, TipoNotificacao.PagamentoAtrasado);

        async Task<ResultadoSincronizacao> VencerEmAsync(int dias)
        {
            var data = Hoje.AddDays(dias);
            await (boleto
                ? AlterarAsync<PedidoCompra>(u, id, p =>
                    (p.DataFaturamento, p.DataVencimento) = (data.AddDays(-21), data))
                : AlterarAsync<Parcela>(u, id, p => p.DataVencimento = data));
            return await GerarAsync(u);
        }

        Assert.Equal(new ResultadoSincronizacao(1, 0, 0), await GerarAsync(u));

        // Ainda dentro do prazo: o mesmo aviso, com a data nova.
        Assert.Equal(new ResultadoSincronizacao(0, 1, 0), await VencerEmAsync(2));
        Assert.Contains("17/06/2027", Assert.Single(await ListarAsync(u)).Mensagem);

        // Para trás vira vencido; de volta para o futuro, o vencido acaba e o lembrete renasce.
        Assert.Equal(new ResultadoSincronizacao(1, 0, 1), await VencerEmAsync(-1));
        Assert.Equal(vencido, (await ListarAsync(u)).Single(a => !a.Resolvida).Tipo);
        Assert.Equal(new ResultadoSincronizacao(1, 0, 1), await VencerEmAsync(3));
        Assert.Equal(proximo, (await ListarAsync(u)).Single(a => !a.Resolvida).Tipo);

        // Para bem longe não há mais o que avisar.
        Assert.Equal(new ResultadoSincronizacao(0, 0, 1), await VencerEmAsync(60));
        Assert.All(await ListarAsync(u), a => Assert.True(a.Resolvida));
    }

    [Fact]
    public async Task Parcela_usa_o_saldo_restante_e_resolve_quando_quitada()
    {
        var u = await NovoUsuarioAsync();
        var parcela = await ParcelaAsync(u, Hoje.AddDays(-2));
        await GerarAsync(u);
        var aviso = Assert.Single(await ListarAsync(u));
        Assert.Equal(TipoNotificacao.PagamentoAtrasado, aviso.Tipo);
        Assert.Equal(PrioridadeNotificacao.Urgente, aviso.Prioridade);
        Assert.Equal("O cliente Maria possui um pagamento pendente de R$ 100,00, vencido em 13/06/2027.", aviso.Mensagem);

        await AlterarAsync<Parcela>(u, parcela.Id, p => p.RegistrarPagamento(30));
        Assert.Equal(new ResultadoSincronizacao(0, 1, 0), await GerarAsync(u));
        aviso = Assert.Single(await ListarAsync(u));
        Assert.Contains("R$ 70,00", aviso.Mensagem);
        Assert.False(aviso.Resolvida);

        await AlterarAsync<Parcela>(u, parcela.Id, p => p.RegistrarPagamento(70));
        await GerarAsync(u);
        Assert.True(Assert.Single(await ListarAsync(u)).Resolvida);
    }

    [Fact]
    public async Task Parcela_proxima_avisa_e_cancelada_resolve()
    {
        var u = await NovoUsuarioAsync();
        var parcela = await ParcelaAsync(u, Hoje.AddDays(3));
        await ParcelaAsync(u, Hoje.AddDays(4));
        await GerarAsync(u);
        var aviso = Assert.Single(await ListarAsync(u));
        Assert.Equal(TipoNotificacao.ClienteAPagar, aviso.Tipo);
        Assert.Equal(parcela.Id, aviso.ReferenciaId);

        await AlterarAsync<Parcela>(u, parcela.Id, p => p.Cancelar());
        await GerarAsync(u);
        Assert.True(Assert.Single(await ListarAsync(u)).Resolvida);
    }

    [Fact]
    public async Task Estoque_passa_de_baixo_para_esgotado_resolve_ao_repor_e_volta_a_avisar()
    {
        var u = await NovoUsuarioAsync();
        var produto = await ProdutoAsync(u, Produto.EstoqueMinimo + 1);
        await GerarAsync(u);
        Assert.Empty(await ListarAsync(u));

        foreach (var quantidade in new[] { 1, 0, 10, 0 })
        {
            await AlterarAsync<Produto>(u, produto.Id, p => p.QuantidadeEstoque = quantidade);
            await GerarAsync(u);
        }

        var avisos = await ListarAsync(u);
        Assert.Equal(
            new[] { TipoNotificacao.EstoqueBaixo, TipoNotificacao.ProdutoEsgotado, TipoNotificacao.ProdutoEsgotado },
            avisos.Select(a => a.Tipo));
        Assert.Equal(new[] { true, true, false }, avisos.Select(a => a.Resolvida));
        Assert.Equal("O produto Kaiak possui apenas 1 unidade disponível.", avisos[0].Mensagem);

        await AlterarAsync<Produto>(u, produto.Id, p => p.Ativo = false);
        await GerarAsync(u);
        Assert.All(await ListarAsync(u), a => Assert.True(a.Resolvida));
    }

    [Theory]
    [InlineData(Produto.EstoqueMinimo + 1, null)]
    [InlineData(Produto.EstoqueMinimo, TipoNotificacao.EstoqueBaixo)]
    [InlineData(0, TipoNotificacao.ProdutoEsgotado)]
    public async Task Estoque_avisa_a_partir_do_minimo(int quantidade, TipoNotificacao? esperado)
    {
        var u = await NovoUsuarioAsync();
        await ProdutoAsync(u, quantidade);
        await GerarAsync(u);
        Assert.Equal(esperado, (await ListarAsync(u)).SingleOrDefault()?.Tipo);
    }

    /// <summary>Produto e cliente são os únicos registros de origem que a API deixa excluir.</summary>
    [Fact]
    public async Task Excluir_o_registro_de_origem_resolve_o_aviso_e_mantem_o_historico()
    {
        var u = await NovoUsuarioAsync();
        var produto = await ProdutoAsync(u, 0);
        var cliente = await GravarAsync(u, new Cliente
        {
            Nome = "Ana", Telefone = "71999990000", DataNascimento = new DateOnly(1990, 6, 15)
        });
        Assert.Equal(new ResultadoSincronizacao(2, 0, 0), await GerarAsync(u));

        var api = _api.ClienteCom(u);
        foreach (var rota in new[] { $"Produtos/{produto.Id}", $"Clientes/{cliente.Id}" })
            Assert.Equal(HttpStatusCode.NoContent, (await api.DeleteAsync($"/api/{rota}")).StatusCode);

        Assert.Equal(new ResultadoSincronizacao(0, 0, 2), await GerarAsync(u));
        Assert.Equal(new ResultadoSincronizacao(0, 0, 0), await GerarAsync(u));
        Assert.Equal(2, (await ListarAsync(u)).Count);
    }

    [Theory]
    [InlineData(2027, 6, 15)]
    [InlineData(2027, 6, 30)]
    [InlineData(2027, 7, 1)]
    [InlineData(2027, 12, 31)]
    [InlineData(2028, 1, 1)]
    public async Task Varios_aniversariantes_do_dia_inclusive_na_virada_do_mes_e_do_ano(int ano, int mes, int dia)
    {
        var u = await NovoUsuarioAsync();
        var data = new DateOnly(ano, mes, dia);
        foreach (var (nome, distancia) in new[] { ("Ana", 0), ("Bia", 0), ("Caio", 0), ("Véspera", -1), ("Seguinte", 1) })
        {
            var aniversario = data.AddDays(distancia);
            await GravarAsync(u, new Cliente
            {
                Nome = nome, Telefone = "71999990000", DataNascimento = new DateOnly(1990, aniversario.Month, aniversario.Day)
            });
        }

        await GerarAsync(u, data);
        Assert.Equal(
            new[] { "Hoje é aniversário de Ana.", "Hoje é aniversário de Bia.", "Hoje é aniversário de Caio." },
            (await ListarAsync(u)).Select(a => a.Mensagem).Order());
    }

    [Fact]
    public async Task Aniversario_avisa_uma_vez_por_ano_so_clientes_ativos()
    {
        var u = await NovoUsuarioAsync();
        Cliente Novo(string nome, DateOnly? nascimento, bool ativo = true) =>
            new() { Nome = nome, Telefone = "71999990000", DataNascimento = nascimento, Ativo = ativo };
        var ana = await GravarAsync(u, Novo("Ana", new DateOnly(1990, 6, 15)));
        await GravarAsync(u, Novo("Inativa", new DateOnly(1990, 6, 15), false));
        await GravarAsync(u, Novo("Outro mês", new DateOnly(1990, 7, 15)));
        await GravarAsync(u, Novo("Sem data", null));

        await GerarAsync(u);
        await GerarAsync(u, Hoje.AddDays(1));
        // De volta ao dia, com o aviso já resolvido: não repete.
        await GerarAsync(u);
        var aviso = Assert.Single(await ListarAsync(u));
        Assert.Equal("Hoje é aniversário de Ana.", aviso.Mensagem);
        Assert.Equal(ana.Id, aviso.ReferenciaId);
        Assert.Equal(PrioridadeNotificacao.Informativa, aviso.Prioridade);
        Assert.True(aviso.Resolvida);

        await GerarAsync(u, Hoje.AddYears(1));
        Assert.Equal(2, (await ListarAsync(u)).Count);
    }

    [Theory]
    [InlineData(2027, 2, 28, 1)]
    [InlineData(2028, 2, 28, 0)]
    [InlineData(2028, 2, 29, 1)]
    public async Task Nascido_em_29_de_fevereiro_e_lembrado_todo_ano(int ano, int mes, int dia, int avisos)
    {
        var u = await NovoUsuarioAsync();
        await GravarAsync(u, new Cliente { Nome = "Bia", Telefone = "71999990000", DataNascimento = new DateOnly(2000, 2, 29) });
        await GerarAsync(u, new DateOnly(ano, mes, dia));
        Assert.Equal(avisos, (await ListarAsync(u)).Count);
    }

    [Fact]
    public async Task O_dia_vira_a_meia_noite_da_Bahia_e_nao_em_UTC()
    {
        var u = await NovoUsuarioAsync();
        await BoletoAsync(u, Hoje);
        // 02:59 UTC do dia seguinte ainda é hoje na loja; 03:00 UTC já é amanhã.
        var virada = Hoje.AddDays(1).ToDateTime(new TimeOnly(3, 0), DateTimeKind.Utc);
        await GerarAsync(u, virada.AddMinutes(-1));
        Assert.Equal(TipoNotificacao.BoletoAVencer, Assert.Single(await ListarAsync(u)).Tipo);
        await GerarAsync(u, virada);
        Assert.Equal(TipoNotificacao.BoletoVencido, (await ListarAsync(u)).Single(a => !a.Resolvida).Tipo);
    }

    [Fact]
    public async Task Execucoes_repetidas_e_simultaneas_nao_duplicam()
    {
        var u = await NovoUsuarioAsync();
        await BoletoAsync(u, Hoje);
        await ParcelaAsync(u, Hoje.AddDays(-1));
        var produto = await ProdutoAsync(u, 1);

        await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(() => GerarAsync(u))));
        Assert.Equal(3, (await ListarAsync(u)).Count);
        Assert.Equal(new ResultadoSincronizacao(0, 0, 0), await GerarAsync(u));

        // Troca de aviso com várias execuções disputando a mesma resolução.
        await AlterarAsync<Produto>(u, produto.Id, p => p.QuantidadeEstoque = 0);
        await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(() => GerarAsync(u))));
        Assert.Equal(4, (await ListarAsync(u)).Count);
    }

    [Fact]
    public async Task Cada_verificacao_isolada_nao_mexe_nos_avisos_das_outras()
    {
        var u = await NovoUsuarioAsync();
        await BoletoAsync(u, Hoje);
        await ParcelaAsync(u, Hoje);
        await ProdutoAsync(u, 0);
        await GravarAsync(u, new Cliente { Nome = "Ana", Telefone = "71999990000", DataNascimento = new DateOnly(1990, 6, 15) });

        var umaCriada = new ResultadoSincronizacao(1, 0, 0);
        var agora = MeioDia(Hoje);
        Assert.Equal(umaCriada, await GerarAsync(u, agora, g => g.GerarBoletosAsync()));
        Assert.Equal(umaCriada, await GerarAsync(u, agora, g => g.GerarContasReceberAsync()));
        Assert.Equal(umaCriada, await GerarAsync(u, agora, g => g.GerarEstoqueAsync()));
        Assert.Equal(umaCriada, await GerarAsync(u, agora, g => g.GerarAniversariantesAsync()));
        Assert.Equal(new ResultadoSincronizacao(0, 0, 0), await GerarAsync(u));
    }

    [Fact]
    public async Task Gerar_para_um_usuario_nao_ve_nem_altera_o_outro_e_sem_usuario_falha()
    {
        var u = await NovoUsuarioAsync();
        var outro = await NovoUsuarioAsync();
        await BoletoAsync(outro, Hoje);
        await GerarAsync(outro);

        Assert.Equal(new ResultadoSincronizacao(0, 0, 0), await GerarAsync(u));
        Assert.Empty(await ListarAsync(u));
        Assert.False(Assert.Single(await ListarAsync(outro)).Resolvida);

        await using var contexto = _api.CriarContexto(null);
        var semUsuario = Gerador(contexto, null, MeioDia(Hoje));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => semUsuario.GerarTodasAsync());
    }

    [Fact]
    public async Task Aviso_geral_valida_nao_duplica_e_pode_ser_resolvido()
    {
        var u = await NovoUsuarioAsync();
        await using var contexto = _api.CriarContexto(u.Id);
        var servico = Servico(contexto, MeioDia(Hoje));
        var evento = new EventoNotificacao(
            TipoNotificacao.AvisoGeral, PrioridadeNotificacao.Informativa, "Aviso", new string('x', 900), "AVISO_1", null, "Sistema");

        Assert.True(await servico.CriarAsync(evento));
        Assert.False(await servico.CriarAsync(evento));
        var aviso = Assert.Single(await ListarAsync(u));
        Assert.Equal(500, aviso.Mensagem.Length);

        await servico.ResolverAsync(aviso.Id);
        Assert.False(await servico.CriarAsync(evento with { UmaVezSo = true }));
        Assert.True(await servico.CriarAsync(evento));

        foreach (var invalido in new[]
        {
            evento with { Titulo = " " }, evento with { Mensagem = "" }, evento with { Chave = "" },
            evento with { ModuloOrigem = "" }, evento with { Tipo = 0 }, evento with { Prioridade = (PrioridadeNotificacao)9 }
        })
            await Assert.ThrowsAsync<InvalidOperationException>(() => servico.CriarAsync(invalido));
    }

    [Fact]
    public async Task Rotas_listam_filtram_paginam_contam_e_marcam_como_lida()
    {
        var u = await NovoUsuarioAsync();
        var api = _api.ClienteCom(u);
        await BoletoAsync(u, Hoje);
        await BoletoAsync(u, Hoje.AddDays(-1));
        var produto = await ProdutoAsync(u, 0);
        await GerarAsync(u);

        async Task<JsonElement> Ler(string rota) => await api.GetFromJsonAsync<JsonElement>($"/api/notificacoes{rota}");
        async Task<int> Total(string rota) => (await Ler(rota)).GetProperty("totalItens").GetInt32();
        async Task<int> Sino() => (await Ler("/contador")).GetProperty("naoLidas").GetInt32();

        Assert.Equal(3, await Sino());
        Assert.Equal(3, await Total(""));
        Assert.Equal(1, await Total("?tipo=1"));
        Assert.Equal(2, await Total("?prioridade=3"));
        Assert.Equal(1, await Total("?prioridade=3&tipo=6&lida=false"));
        Assert.Equal(0, await Total("?lida=true"));

        var pagina = await Ler("?pagina=2&tamanhoPagina=2");
        Assert.Equal(1, pagina.GetProperty("itens").GetArrayLength());
        Assert.Equal(2, pagina.GetProperty("totalPaginas").GetInt32());
        Assert.Equal(1, (await Ler("?pagina=-5&tamanhoPagina=0")).GetProperty("tamanhoPagina").GetInt32());
        Assert.Equal(100, (await Ler("?pagina=2147483647&tamanhoPagina=99999")).GetProperty("tamanhoPagina").GetInt32());
        Assert.Equal(HttpStatusCode.BadRequest, (await api.GetAsync("/api/notificacoes?tipo=99")).StatusCode);

        var id = (await Ler("?tipo=1")).GetProperty("itens")[0].GetProperty("id").GetInt32();
        Assert.Equal(HttpStatusCode.NoContent, (await api.PatchAsync($"/api/notificacoes/{id}/ler", null)).StatusCode);
        var lidaEm = (await Ler($"/{id}")).GetProperty("dataLeitura").GetString();
        Assert.NotNull(lidaEm);
        Assert.Equal(HttpStatusCode.NoContent, (await api.PatchAsync($"/api/notificacoes/{id}/ler", null)).StatusCode);
        Assert.Equal(lidaEm, (await Ler($"/{id}")).GetProperty("dataLeitura").GetString());
        Assert.Equal(2, await Sino());

        // Pendência resolvida sai do sino, mas continua no histórico.
        await AlterarAsync<Produto>(u, produto.Id, p => p.QuantidadeEstoque = 9);
        await GerarAsync(u);
        Assert.Equal(1, await Sino());
        Assert.Equal(1, await Total("/nao-lidas"));
        Assert.Equal(3, await Total(""));

        Assert.Equal(HttpStatusCode.NoContent, (await api.PatchAsync("/api/notificacoes/ler-todas", null)).StatusCode);
        Assert.Equal(0, await Sino());
        Assert.Equal(3, await Total("?lida=true"));
    }

    [Fact]
    public async Task Outro_usuario_nao_le_nem_marca_e_ninguem_cria_pela_api()
    {
        var u = await NovoUsuarioAsync();
        var intruso = _api.ClienteCom(await NovoUsuarioAsync());
        await BoletoAsync(u, Hoje);
        await GerarAsync(u);
        var id = Assert.Single(await ListarAsync(u)).Id;

        Assert.Equal(HttpStatusCode.NotFound, (await intruso.GetAsync($"/api/notificacoes/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await intruso.PatchAsync($"/api/notificacoes/{id}/ler", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await intruso.PatchAsync($"/api/notificacoes/ler-todas?usuarioId={u.Id}", null)).StatusCode);
        var lista = await intruso.GetFromJsonAsync<JsonElement>($"/api/notificacoes?usuarioId={u.Id}");
        Assert.Equal(0, lista.GetProperty("totalItens").GetInt32());
        Assert.False(Assert.Single(await ListarAsync(u)).Lida);

        Assert.Equal(HttpStatusCode.MethodNotAllowed,
            (await intruso.PostAsJsonAsync("/api/notificacoes", new { titulo = "falsa" })).StatusCode);

        // Não há exclusão pela API, nem para quem é dono.
        foreach (var cliente in new[] { intruso, _api.ClienteCom(u) })
            Assert.Equal(HttpStatusCode.MethodNotAllowed, (await cliente.DeleteAsync($"/api/notificacoes/{id}")).StatusCode);
        Assert.Single(await ListarAsync(u));
    }

    private const string RotaConfiguracoes = "/api/configuracoes-notificacoes";

    private static Dictionary<string, object?> Preferencias(params (string Campo, object? Valor)[] mudancas)
    {
        var corpo = new Dictionary<string, object?>
        {
            ["notificarBoletos"] = true, ["diasAntecedenciaBoletos"] = 3, ["notificarBoletosVencidos"] = true,
            ["notificarContasReceber"] = true, ["diasAntecedenciaContasReceber"] = 3, ["notificarPagamentosAtrasados"] = true,
            ["notificarEstoqueBaixo"] = true, ["notificarProdutosEsgotados"] = true, ["notificarAniversarios"] = true,
            ["receberResumoEmail"] = true
        };
        foreach (var (campo, valor) in mudancas)
            corpo[campo] = valor;
        return corpo;
    }

    private async Task ConfigurarAsync(Usuario u, params (string Campo, object? Valor)[] mudancas)
    {
        var resposta = await _api.ClienteCom(u).PutAsJsonAsync(RotaConfiguracoes, Preferencias(mudancas));
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }

    /// <summary>Só as preferências, na ordem dos nomes, para comparar sem a data.</summary>
    private static string Resumo(JsonElement json) => string.Join(";", json.EnumerateObject()
        .Where(p => p.Name != "dataAtualizacao").OrderBy(p => p.Name, StringComparer.Ordinal).Select(p => $"{p.Name}={p.Value}"));

    private static string Resumo(Dictionary<string, object?> corpo) => Resumo(JsonSerializer.SerializeToElement(corpo));

    private static async Task<string> LerPreferenciasAsync(HttpClient api) =>
        Resumo(await api.GetFromJsonAsync<JsonElement>(RotaConfiguracoes));

    private async Task<int> LinhasDeConfiguracaoAsync(Usuario u)
    {
        await using var contexto = _api.CriarContexto(u.Id);
        return await contexto.ConfiguracoesNotificacao.CountAsync();
    }

    [Fact]
    public async Task Configuracao_nasce_padrao_uma_so_vez_atualiza_e_restaura()
    {
        var u = await NovoUsuarioAsync();
        var api = _api.ClienteCom(u);

        // Várias abas no primeiro acesso.
        var leituras = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => LerPreferenciasAsync(api)));
        Assert.All(leituras, l => Assert.Equal(Resumo(Preferencias()), l));
        Assert.Equal(1, await LinhasDeConfiguracaoAsync(u));

        // Cada campo com um valor diferente do padrão, para pegar troca entre eles.
        foreach (var campo in Preferencias().Keys)
        {
            var mudado = Preferencias((campo, campo.StartsWith("dias") ? 12 : false));
            var resposta = await api.PutAsJsonAsync(RotaConfiguracoes, mudado);
            Assert.Equal(Resumo(mudado), Resumo(await resposta.Content.ReadFromJsonAsync<JsonElement>()));
            Assert.Equal(Resumo(mudado), await LerPreferenciasAsync(api));
        }

        var restaurada = await api.PostAsync($"{RotaConfiguracoes}/restaurar-padrao", null);
        Assert.Equal(Resumo(Preferencias()), Resumo(await restaurada.Content.ReadFromJsonAsync<JsonElement>()));
        Assert.Equal(Resumo(Preferencias()), await LerPreferenciasAsync(api));
        Assert.Equal(1, await LinhasDeConfiguracaoAsync(u));
    }

    [Theory]
    [InlineData("diasAntecedenciaBoletos", -1)]
    [InlineData("diasAntecedenciaBoletos", 31)]
    [InlineData("diasAntecedenciaContasReceber", -1)]
    [InlineData("diasAntecedenciaContasReceber", 31)]
    [InlineData("diasAntecedenciaBoletos", 1.5)]
    [InlineData("diasAntecedenciaBoletos", "abc")]
    [InlineData("diasAntecedenciaContasReceber", null)]
    [InlineData("notificarEstoqueBaixo", null)]
    public async Task Configuracao_invalida_e_recusada_e_nada_muda(string campo, object? valor)
    {
        var u = await NovoUsuarioAsync();
        await ConfigurarAsync(u, ("diasAntecedenciaBoletos", 7));
        var api = _api.ClienteCom(u);

        var resposta = await api.PutAsJsonAsync(RotaConfiguracoes, Preferencias((campo, valor)));
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);

        // Campo ausente também: não pode virar "desligado".
        var incompleto = Preferencias();
        incompleto.Remove(campo);
        Assert.Equal(HttpStatusCode.BadRequest, (await api.PutAsJsonAsync(RotaConfiguracoes, incompleto)).StatusCode);
        Assert.Equal(Resumo(Preferencias(("diasAntecedenciaBoletos", 7))), await LerPreferenciasAsync(api));
    }

    [Fact]
    public async Task Configuracao_e_de_cada_conta_e_continua_depois_de_sair_e_entrar()
    {
        async Task<HttpClient> EntrarAsync(string email)
        {
            var resposta = await _api.CreateClient().PostAsJsonAsync("/api/Auth/login", new { email, senha = AmbienteDeTeste.Senha });
            return _api.ClienteCom((await resposta.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("token").GetString()!);
        }

        // Ids de outra conta no corpo são ignorados.
        var corpo = Preferencias(("diasAntecedenciaBoletos", 9), ("notificarAniversarios", false),
            ("usuarioId", _api.UsuarioB.Id), ("id", 1));
        var resposta = await (await EntrarAsync("a@teste.local")).PutAsJsonAsync(
            $"{RotaConfiguracoes}?usuarioId={_api.UsuarioB.Id}", corpo);
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);

        Assert.Equal(Resumo(Preferencias(("diasAntecedenciaBoletos", 9), ("notificarAniversarios", false))),
            await LerPreferenciasAsync(await EntrarAsync("a@teste.local")));
        Assert.Equal(Resumo(Preferencias()), await LerPreferenciasAsync(await EntrarAsync("b@teste.local")));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(7)]
    [InlineData(30)]
    public async Task Antecedencia_escolhida_vale_ate_o_ultimo_dia(int dias)
    {
        var u = await NovoUsuarioAsync();
        // Boletos e pagamentos com prazos diferentes, para provar que um não usa o do outro.
        var diasParcela = 30 - dias;
        await ConfigurarAsync(u, ("diasAntecedenciaBoletos", dias), ("diasAntecedenciaContasReceber", diasParcela));
        var boleto = await BoletoAsync(u, Hoje.AddDays(dias));
        await BoletoAsync(u, Hoje.AddDays(dias + 1));
        var parcela = await ParcelaAsync(u, Hoje.AddDays(diasParcela));
        await ParcelaAsync(u, Hoje.AddDays(diasParcela + 1));
        await GerarAsync(u);

        var avisos = await ListarAsync(u);
        Assert.Equal(2, avisos.Count);
        Assert.Equal(boleto.Id, avisos.Single(a => a.Tipo == TipoNotificacao.BoletoAVencer).ReferenciaId);
        Assert.Equal(parcela.Id, avisos.Single(a => a.Tipo == TipoNotificacao.ClienteAPagar).ReferenciaId);
    }

    [Theory]
    [InlineData("notificarBoletos", TipoNotificacao.BoletoAVencer)]
    [InlineData("notificarBoletosVencidos", TipoNotificacao.BoletoVencido)]
    [InlineData("notificarContasReceber", TipoNotificacao.ClienteAPagar)]
    [InlineData("notificarPagamentosAtrasados", TipoNotificacao.PagamentoAtrasado)]
    [InlineData("notificarEstoqueBaixo", TipoNotificacao.EstoqueBaixo)]
    [InlineData("notificarProdutosEsgotados", TipoNotificacao.ProdutoEsgotado)]
    [InlineData("notificarAniversarios", TipoNotificacao.AniversarioCliente)]
    public async Task Aviso_desligado_nao_cria_mantem_os_antigos_e_ao_religar_nao_duplica(string campo, TipoNotificacao tipo)
    {
        // Desligado antes: só esse tipo não nasce. Religado: a pendência que ainda existe é encontrada.
        var u = await NovoUsuarioAsync();
        await TodasAsPendenciasAsync(u);
        await ConfigurarAsync(u, (campo, false));
        Assert.Equal(new ResultadoSincronizacao(6, 0, 0, Ignoradas: 1), await GerarAsync(u));
        Assert.DoesNotContain(await ListarAsync(u), a => a.Tipo == tipo);
        await ConfigurarAsync(u);
        Assert.Equal(new ResultadoSincronizacao(1, 0, 0), await GerarAsync(u));
        Assert.Equal(7, (await ListarAsync(u)).Select(a => a.Tipo).Distinct().Count());

        // Desligado depois: o aviso continua aberto, e religar não repete.
        foreach (var ligado in new[] { false, true })
        {
            await ConfigurarAsync(u, (campo, ligado));
            Assert.Equal(new ResultadoSincronizacao(0, 0, 0), await GerarAsync(u));
        }
        Assert.All(await ListarAsync(u), a => Assert.False(a.Resolvida));
    }

    /// <summary>Uma pendência de cada tipo de aviso.</summary>
    private async Task TodasAsPendenciasAsync(Usuario dono)
    {
        await BoletoAsync(dono, Hoje);
        await BoletoAsync(dono, Hoje.AddDays(-1));
        await ParcelaAsync(dono, Hoje);
        await ParcelaAsync(dono, Hoje.AddDays(-1));
        await ProdutoAsync(dono, 1);
        await ProdutoAsync(dono, 0, "Essencial");
        await GravarAsync(dono, new Cliente { Nome = "Ana", Telefone = "71999990000", DataNascimento = new DateOnly(1990, 6, 15) });
    }

    [Fact]
    public async Task Cada_conta_recebe_so_o_que_escolheu_mesmo_depois_de_reiniciar_a_API()
    {
        var (nenhum, soEstoque, padrao) = (await NovoUsuarioAsync(), await NovoUsuarioAsync(), await NovoUsuarioAsync());
        var desligados = Preferencias().Where(p => p.Value is bool).Select(p => (p.Key, (object?)false)).ToArray();
        await ConfigurarAsync(nenhum, desligados);
        await ConfigurarAsync(soEstoque, desligados.Where(p => p.Key != "notificarEstoqueBaixo").ToArray());
        foreach (var u in new[] { nenhum, soEstoque, padrao })
            await TodasAsPendenciasAsync(u);

        // Outro processo da API, sobre o mesmo banco.
        await using (var reiniciada = _api.WithWebHostBuilder(_ => { }))
        {
            var cliente = reiniciada.CreateClient();
            cliente.DefaultRequestHeaders.Authorization = _api.ClienteCom(nenhum).DefaultRequestHeaders.Authorization;
            Assert.Equal(Resumo(Preferencias(desligados)), await LerPreferenciasAsync(cliente));
        }

        Assert.Equal(new ResultadoSincronizacao(0, 0, 0, Ignoradas: 7), await GerarAsync(nenhum));
        Assert.Equal(new ResultadoSincronizacao(1, 0, 0, Ignoradas: 6), await GerarAsync(soEstoque));
        Assert.Equal(new ResultadoSincronizacao(7, 0, 0), await GerarAsync(padrao));
        Assert.Equal(TipoNotificacao.EstoqueBaixo, Assert.Single(await ListarAsync(soEstoque)).Tipo);
    }

    private class ContadorDeComandos : DbCommandInterceptor
    {
        public int Total;
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand comando, CommandEventData dados, InterceptionResult<DbDataReader> resultado, CancellationToken c = default)
        {
            Total++;
            return base.ReaderExecutingAsync(comando, dados, resultado, c);
        }
    }

    /// <summary>O tempo só vai para a saída, porque depende da máquina. O número de consultas é fixo.</summary>
    [Theory]
    [InlineData(100)]
    [InlineData(1_000)]
    [InlineData(10_000)]
    public async Task O_numero_de_consultas_nao_cresce_com_a_quantidade_de_avisos(int avisos)
    {
        var u = await NovoUsuarioAsync();
        await using (var preparo = _api.CriarContexto(u.Id))
        {
            preparo.AddRange(Enumerable.Range(1, avisos).Select(i => new Produto { Nome = $"Produto {i}" }));
            await preparo.SaveChangesAsync();
        }

        async Task<T> MedirAsync<T>(string nome, int consultas, Func<AppDbContext, Task<T>> acao)
        {
            var contador = new ContadorDeComandos();
            await using var contexto = _api.CriarContexto(u.Id, contador);
            var inicio = Stopwatch.GetTimestamp();
            var resultado = await acao(contexto);
            _saida.WriteLine($"{avisos} avisos, {nome}: {Stopwatch.GetElapsedTime(inicio).TotalMilliseconds:F0} ms, {contador.Total} comandos");
            if (consultas > 0)
                Assert.Equal(consultas, contador.Total);
            return resultado;
        }

        var agora = MeioDia(Hoje);
        Assert.Equal(avisos, (await MedirAsync("criar", 0, c => Gerador(c, u.Id, agora).GerarTodasAsync())).Criadas);
        // Preferências, quatro verificações e os avisos abertos.
        Assert.Equal(new ResultadoSincronizacao(0, 0, 0),
            await MedirAsync("verificar sem novidade", 6, c => Gerador(c, u.Id, agora).GerarTodasAsync()));

        Assert.Equal(avisos, (await MedirAsync("contador", 1, c => Servico(c, agora).ContarNaoLidasAsync())).NaoLidas);
        foreach (var pagina in new[] { 1, avisos / 20 })
        {
            var lista = await MedirAsync($"página {pagina}", 2,
                c => Servico(c, agora).ListarAsync(new NotificacaoFiltroDto { Pagina = pagina, TamanhoPagina = 20 }));
            Assert.Equal((20, avisos), (lista.Itens.Count, lista.TotalItens));
        }
    }

    [Fact]
    public async Task Diminuir_os_dias_ou_desligar_nao_resolve_mas_pagar_resolve()
    {
        var u = await NovoUsuarioAsync();
        await ConfigurarAsync(u, ("diasAntecedenciaBoletos", 30));
        var pedido = await BoletoAsync(u, Hoje.AddDays(20));
        await GerarAsync(u);

        await ConfigurarAsync(u, ("diasAntecedenciaBoletos", 0), ("notificarBoletos", false));
        Assert.Equal(new ResultadoSincronizacao(0, 0, 0), await GerarAsync(u));
        Assert.False(Assert.Single(await ListarAsync(u)).Resolvida);

        await AlterarAsync<PedidoCompra>(u, pedido.Id, p => p.Situacao = SituacaoPedidoCompra.Pago);
        Assert.Equal(new ResultadoSincronizacao(0, 0, 1), await GerarAsync(u));
        Assert.True(Assert.Single(await ListarAsync(u)).Resolvida);
    }
}
