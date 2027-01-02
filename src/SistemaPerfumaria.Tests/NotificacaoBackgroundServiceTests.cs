using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SistemaPerfumaria.API.BackgroundServices;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.Tests;

/// <summary>Agendamento, com relógio controlado e sem banco.</summary>
public class NotificacaoAgendamentoTests
{
    private static readonly TimeSpan Limite = TimeSpan.FromSeconds(10);

    /// <summary>Relógio em que o temporizador só dispara quando o teste manda.</summary>
    private class RelogioManual : TimeProvider
    {
        private TimerCallback? _disparar;
        private object? _estado;
        public TimeSpan Periodo { get; private set; }
        public DateTimeOffset Agora { get; set; } = DateTimeOffset.UtcNow;
        public override DateTimeOffset GetUtcNow() => Agora;

        public void Disparar() => _disparar!(_estado);

        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            (_disparar, _estado, Periodo) = (callback, state, period);
            return new Temporizador(this);
        }

        private class Temporizador(RelogioManual relogio) : ITimer
        {
            public bool Change(TimeSpan dueTime, TimeSpan period)
            {
                relogio.Periodo = period;
                return true;
            }
            public void Dispose() { }
            public ValueTask DisposeAsync() => ValueTask.CompletedTask;
        }
    }

    private class ProcessadorFalso : IProcessadorNotificacaoServico
    {
        private int _simultaneos;
        public int Ciclos;
        public int MaximoSimultaneos;
        public readonly SemaphoreSlim Iniciou = new(0);
        public Func<int, CancellationToken, Task> Acao = (_, _) => Task.CompletedTask;

        public async Task<ResultadoProcessamento> ProcessarTodosAsync(CancellationToken cancelamento = default)
        {
            MaximoSimultaneos = Math.Max(MaximoSimultaneos, Interlocked.Increment(ref _simultaneos));
            var ciclo = Interlocked.Increment(ref Ciclos);
            Iniciou.Release();
            try
            {
                await Acao(ciclo, cancelamento);
                return new ResultadoProcessamento(1, 0, 2, 0, 3, 4);
            }
            finally
            {
                Interlocked.Decrement(ref _simultaneos);
            }
        }

        public int CiclosDeResumo;
        public Func<Task<ResultadoResumos>> AoEnviarResumos = () => Task.FromResult(new ResultadoResumos(0, 0));

        public Task<ResultadoResumos> EnviarResumosAsync(
            OrigemExecucao origem = OrigemExecucao.Automatica, CancellationToken cancelamento = default)
        {
            Interlocked.Increment(ref CiclosDeResumo);
            return AoEnviarResumos();
        }
    }

    private class RegistroDeLog : ILogger<NotificacaoBackgroundService>
    {
        private readonly List<string> _linhas = new();
        public string Texto { get { lock (_linhas) return string.Join("\n", _linhas); } }
        public IDisposable? BeginScope<T>(T state) where T : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<T>(LogLevel nivel, EventId id, T estado, Exception? erro, Func<T, Exception?, string> formatar)
        {
            lock (_linhas) _linhas.Add($"{nivel}: {formatar(estado, erro)} {erro}");
        }
    }

    private readonly RelogioManual _relogio = new();
    private readonly ProcessadorFalso _processador = new();
    private readonly RegistroDeLog _log = new();

    private NotificacaoBackgroundService Servico(bool habilitado = true, int intervalo = 15, bool email = false)
    {
        var provedor = new ServiceCollection()
            .AddScoped<IProcessadorNotificacaoServico>(_ => _processador).BuildServiceProvider();
        return new NotificacaoBackgroundService(
            provedor.GetRequiredService<IServiceScopeFactory>(),
            Options.Create(new NotificacaoOptions { Habilitado = habilitado, IntervaloMinutos = intervalo, EmailHabilitado = email }),
            _relogio, _log);
    }

    private async Task EsperarCicloAsync() => Assert.True(await _processador.Iniciou.WaitAsync(Limite), "O ciclo não começou.");

    private async Task EsperarLogAsync(string trecho, int vezes = 1)
    {
        var fim = DateTime.UtcNow + Limite;
        while (_log.Texto.Split(trecho).Length - 1 < vezes)
        {
            Assert.True(DateTime.UtcNow < fim, $"Não apareceu no log: {trecho}");
            await Task.Delay(10);
        }
    }

    [Fact]
    public async Task Executa_ao_iniciar_e_depois_so_quando_o_intervalo_vence()
    {
        var servico = Servico(intervalo: 7);
        await servico.StartAsync(default);
        await EsperarCicloAsync();
        await EsperarLogAsync("concluído");
        Assert.Equal(TimeSpan.FromMinutes(7), _relogio.Periodo);

        await Task.Delay(100);
        Assert.Equal(1, _processador.Ciclos);

        _relogio.Disparar();
        await EsperarCicloAsync();
        await EsperarLogAsync("concluído", 2);
        Assert.Equal(2, _processador.Ciclos);
        Assert.Contains("2 criadas, 0 atualizadas, 3 resolvidas, 4 ignoradas", _log.Texto);
        await servico.StopAsync(default);
    }

    [Fact]
    public async Task Ciclo_e_adiantado_para_cair_no_horario_do_resumo_e_depois_volta_ao_intervalo()
    {
        // 07:57 em Brasília: o intervalo de 15 minutos passaria das 08:05.
        _relogio.Agora = new DateTimeOffset(2027, 6, 15, 10, 57, 0, TimeSpan.Zero);
        var servico = Servico(email: true);
        await servico.StartAsync(default);
        await EsperarPeriodoAsync(new TimeSpan(0, 8, 1));

        _relogio.Agora = new DateTimeOffset(2027, 6, 15, 11, 5, 1, TimeSpan.Zero);
        _relogio.Disparar();
        await EsperarPeriodoAsync(TimeSpan.FromMinutes(15));
        Assert.Equal(2, _processador.CiclosDeResumo);
        await servico.StopAsync(default);
    }

    private async Task EsperarPeriodoAsync(TimeSpan esperado)
    {
        var fim = DateTime.UtcNow + Limite;
        while (_relogio.Periodo != esperado)
        {
            Assert.True(DateTime.UtcNow < fim, $"Esperado {esperado}, mas está em {_relogio.Periodo}");
            await Task.Delay(10);
        }
    }

    [Fact]
    public async Task Desabilitado_nao_processa()
    {
        var servico = Servico(habilitado: false);
        await servico.StartAsync(default);
        await servico.ExecuteTask!.WaitAsync(Limite);
        Assert.Equal(0, _processador.Ciclos);
        Assert.Contains("desabilitada", _log.Texto);
    }

    [Fact]
    public async Task Falha_em_um_ciclo_nao_impede_o_proximo_nem_expoe_a_mensagem()
    {
        // O cancelamento avulso (um tempo esgotado, por exemplo) também não pode encerrar o serviço.
        _processador.Acao = (ciclo, _) => ciclo switch
        {
            1 => throw new InvalidOperationException("Password=segredo"),
            2 => throw new OperationCanceledException(),
            _ => Task.CompletedTask
        };
        var servico = Servico();
        await servico.StartAsync(default);
        await EsperarLogAsync("falhou");
        _relogio.Disparar();
        await EsperarLogAsync("falhou", 2);
        _relogio.Disparar();
        await EsperarLogAsync("concluído");

        Assert.Contains("InvalidOperationException", _log.Texto);
        Assert.DoesNotContain("segredo", _log.Texto);
        await servico.StopAsync(default);
    }

    [Fact]
    public async Task Resumo_roda_mesmo_se_a_geracao_falha_e_a_falha_dele_nao_para_o_servico()
    {
        _processador.Acao = (ciclo, _) => ciclo == 1 ? throw new InvalidOperationException() : Task.CompletedTask;
        _processador.AoEnviarResumos = () => throw new InvalidOperationException("Password=segredo");
        var servico = Servico();
        await servico.StartAsync(default);
        await EsperarLogAsync("resumos diários falhou");
        _relogio.Disparar();
        await EsperarLogAsync("resumos diários falhou", 2);
        Assert.Equal(2, _processador.Ciclos);
        Assert.Equal(2, _processador.CiclosDeResumo);
        Assert.DoesNotContain("segredo", _log.Texto);
        await servico.StopAsync(default);
    }

    [Fact]
    public async Task Ciclo_demorado_nao_segura_a_inicializacao_nem_se_sobrepoe()
    {
        var liberar = new TaskCompletionSource();
        _processador.Acao = (_, _) => liberar.Task;
        var servico = Servico();
        await servico.StartAsync(default).WaitAsync(Limite);
        await EsperarCicloAsync();

        // Vários intervalos vencem durante o primeiro ciclo.
        for (var i = 0; i < 3; i++)
            _relogio.Disparar();
        await Task.Delay(100);
        Assert.Equal(1, _processador.Ciclos);

        liberar.SetResult();
        await EsperarLogAsync("concluído", 2);
        await Task.Delay(100);
        Assert.Equal(2, _processador.Ciclos);
        Assert.Equal(1, _processador.MaximoSimultaneos);
        await servico.StopAsync(default);
    }

    [Fact]
    public async Task Encerrar_cancela_o_ciclo_em_andamento_sem_registrar_erro()
    {
        _processador.Acao = (_, cancelamento) => Task.Delay(Timeout.Infinite, cancelamento);
        var servico = Servico();
        await servico.StartAsync(default);
        await EsperarCicloAsync();

        await servico.StopAsync(default).WaitAsync(Limite);
        Assert.True(servico.ExecuteTask!.IsCompletedSuccessfully);
        Assert.DoesNotContain("Error", _log.Texto);
        Assert.Contains("encerrada", _log.Texto);
    }
}

/// <summary>API real com o serviço ligado, sobre o banco.</summary>
public class NotificacaoBackgroundServiceTests : IClassFixture<AmbienteDeTeste>
{
    private readonly AmbienteDeTeste _api;

    public NotificacaoBackgroundServiceTests(AmbienteDeTeste api) => _api = api;

    private WebApplicationFactory<Program> Ligada(Action<IServiceCollection>? servicos = null) =>
        _api.WithWebHostBuilder(b =>
        {
            b.UseSetting("Notificacoes:Habilitado", "true");
            if (servicos is not null)
                b.ConfigureServices(servicos);
        });

    private Task<Usuario> NovoUsuarioAsync(bool ativo = true) => _api.NovoUsuarioAsync(ativo);

    private async Task BoletoVencidoAsync(Usuario u, string marca)
    {
        await using var contexto = _api.CriarContexto(u.Id);
        var vencimento = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-10);
        var registro = new Marca { Nome = marca };
        contexto.Marcas.Add(registro);
        await contexto.SaveChangesAsync();
        contexto.PedidosCompra.Add(new PedidoCompra
        {
            UsuarioId = u.Id, MarcaId = registro.Id, Modalidade = ModalidadePagamentoCompra.PosPago,
            DataFaturamento = vencimento.AddDays(-21), DataVencimento = vencimento
        });
        await contexto.SaveChangesAsync();
    }

    private async Task<List<Notificacao>> ListarAsync(Usuario u)
    {
        await using var contexto = _api.CriarContexto(u.Id);
        return await contexto.Notificacoes.AsNoTracking().ToListAsync();
    }

    private static async Task<ResultadoProcessamento> ProcessarAsync(WebApplicationFactory<Program> api)
    {
        await using var escopo = api.Services.CreateAsyncScope();
        return await escopo.ServiceProvider.GetRequiredService<IProcessadorNotificacaoServico>().ProcessarTodosAsync();
    }

    [Fact]
    public async Task Ao_iniciar_encontra_o_que_venceu_com_a_API_parada_e_reiniciar_nao_duplica()
    {
        var (u1, u2, inativo) = (await NovoUsuarioAsync(), await NovoUsuarioAsync(), await NovoUsuarioAsync(ativo: false));
        await BoletoVencidoAsync(u1, "Marca-U1");
        await BoletoVencidoAsync(u2, "Marca-U2");
        await BoletoVencidoAsync(inativo, "Marca-Inativo");

        await using (var api = Ligada())
        {
            Assert.Equal(HttpStatusCode.OK, (await api.CreateClient().GetAsync("/health")).StatusCode);
            var fim = DateTime.UtcNow.AddSeconds(20);
            while ((await ListarAsync(u2)).Count == 0 && DateTime.UtcNow < fim)
                await Task.Delay(50);
        }

        // Cada conta recebe só o que é dela, sem nenhuma requisição ou token.
        foreach (var (usuario, marca) in new[] { (u1, "Marca-U1"), (u2, "Marca-U2") })
        {
            var aviso = Assert.Single(await ListarAsync(usuario));
            Assert.Equal(TipoNotificacao.BoletoVencido, aviso.Tipo);
            Assert.Contains(marca, aviso.Mensagem);
        }
        Assert.Empty(await ListarAsync(inativo));

        // Outro processo começa do zero, e duas instâncias verificam ao mesmo tempo.
        await using var instancia1 = Ligada();
        await using var instancia2 = Ligada();
        var resultados = await Task.WhenAll(ProcessarAsync(instancia1), ProcessarAsync(instancia2));
        Assert.All(resultados, r => Assert.Equal(0, r.Falhas));
        Assert.Single(await ListarAsync(u1));
        Assert.Single(await ListarAsync(u2));
    }

    [Fact]
    public async Task Duas_instancias_criando_ao_mesmo_tempo_nao_duplicam()
    {
        var u = await NovoUsuarioAsync();
        for (var i = 0; i < 5; i++)
            await BoletoVencidoAsync(u, $"Marca{i}");

        var resultados = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Task.Run(() => ProcessarAsync(_api))));
        Assert.All(resultados, r => Assert.Equal(0, r.Falhas));
        Assert.Equal(5, (await ListarAsync(u)).Count);
    }

    [Fact]
    public async Task O_proximo_ciclo_usa_a_configuracao_nova_de_cada_conta_sem_reiniciar()
    {
        var (desligou, padrao) = (await NovoUsuarioAsync(), await NovoUsuarioAsync());
        await using var api = Ligada();
        async Task DesligarVencidosAsync(bool desligar)
        {
            await using var contexto = _api.CriarContexto(desligou.Id);
            var configuracao = await contexto.ConfiguracoesNotificacao.SingleOrDefaultAsync()
                ?? contexto.Add(new ConfiguracaoNotificacao()).Entity;
            configuracao.NotificarBoletosVencidos = !desligar;
            await contexto.SaveChangesAsync();
        }

        await DesligarVencidosAsync(true);
        await BoletoVencidoAsync(desligou, "Marca-D");
        await BoletoVencidoAsync(padrao, "Marca-P");
        Assert.Equal(0, (await ProcessarAsync(api)).Falhas);
        Assert.Empty(await ListarAsync(desligou));
        Assert.Single(await ListarAsync(padrao));

        await DesligarVencidosAsync(false);
        await ProcessarAsync(api);
        Assert.Single(await ListarAsync(desligou));
        Assert.Single(await ListarAsync(padrao));
    }

    /// <summary>Falha só para uma conta; para as outras usa as consultas reais.</summary>
    private class PendenciaComFalha(IUsuarioAtual atual, int falhaPara, IPendenciaRepositorio real) : IPendenciaRepositorio
    {
        public Task<IReadOnlyList<API.DTOs.BoletoPendente>> ListarBoletosAsync(DateOnly ate, CancellationToken c = default) =>
            atual.Id == falhaPara ? throw new TimeoutException("falha de propósito") : real.ListarBoletosAsync(ate, c);
        public Task<IReadOnlyList<API.DTOs.ParcelaPendente>> ListarParcelasAsync(DateOnly ate, CancellationToken c = default) =>
            real.ListarParcelasAsync(ate, c);
        public Task<IReadOnlyList<API.DTOs.ProdutoEmFalta>> ListarProdutosEmFaltaAsync(CancellationToken c = default) =>
            real.ListarProdutosEmFaltaAsync(c);
        public Task<IReadOnlyList<API.DTOs.Aniversariante>> ListarAniversariantesAsync(DateOnly dia, CancellationToken c = default) =>
            real.ListarAniversariantesAsync(dia, c);
    }

    [Fact]
    public async Task Falha_em_uma_conta_nao_impede_as_outras_nem_derruba_a_API()
    {
        var (comFalha, seguinte) = (await NovoUsuarioAsync(), await NovoUsuarioAsync());
        await BoletoVencidoAsync(comFalha, "Marca-F");
        await BoletoVencidoAsync(seguinte, "Marca-S");

        await using var api = Ligada(s => s.Replace(ServiceDescriptor.Scoped<IPendenciaRepositorio>(p =>
            new PendenciaComFalha(p.GetRequiredService<IUsuarioAtual>(), comFalha.Id,
                ActivatorUtilities.CreateInstance<API.Repositorio.PendenciaRepositorio>(p)))));

        Assert.Equal(1, (await ProcessarAsync(api)).Falhas);
        Assert.Empty(await ListarAsync(comFalha));
        Assert.Single(await ListarAsync(seguinte));
        Assert.Equal(HttpStatusCode.OK, (await api.CreateClient().GetAsync("/health")).StatusCode);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("1441")]
    public void Intervalo_invalido_impede_a_inicializacao(string minutos)
    {
        using var api = _api.WithWebHostBuilder(b => b.UseSetting("Notificacoes:IntervaloMinutos", minutos));
        var erro = Assert.Throws<OptionsValidationException>(() => api.CreateClient());
        Assert.Contains("entre 1 e 1440", erro.Message);
    }

    [Fact]
    public void Identidade_em_segundo_plano_nao_vale_em_requisicao_nem_troca_de_dono()
    {
        var acessor = new HttpContextAccessor();
        var atual = new UsuarioAtual(acessor);
        Assert.Null(atual.Id);
        atual.AssumirSemRequisicao(5);
        Assert.Equal(5, atual.Id);
        Assert.Throws<InvalidOperationException>(() => atual.AssumirSemRequisicao(6));

        acessor.HttpContext = new DefaultHttpContext();
        Assert.Null(atual.Id);
        Assert.Throws<InvalidOperationException>(() => atual.AssumirSemRequisicao(5));
    }
}
