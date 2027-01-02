using System.Globalization;
using Microsoft.Extensions.Options;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Regras;

namespace SistemaPerfumaria.API.Servicos;

public class GeradorNotificacaoServico : IGeradorNotificacaoServico
{
    private const string ModuloCompras = "Compras";
    private const string ModuloRecebimentos = "Recebimentos";
    private const string ModuloEstoque = "Estoque";
    private const string ModuloClientes = "Clientes";

    private static readonly TipoNotificacao[] TiposBoleto =
        { TipoNotificacao.BoletoAVencer, TipoNotificacao.BoletoVencido };
    private static readonly TipoNotificacao[] TiposContasReceber =
        { TipoNotificacao.ClienteAPagar, TipoNotificacao.PagamentoAtrasado };
    private static readonly TipoNotificacao[] TiposEstoque =
        { TipoNotificacao.EstoqueBaixo, TipoNotificacao.ProdutoEsgotado };
    private static readonly TipoNotificacao[] TiposAniversario =
        { TipoNotificacao.AniversarioCliente };

    private readonly IPendenciaRepositorio _pendencias;
    private readonly INotificacaoServico _notificacoes;
    private readonly IConfiguracaoNotificacaoRepositorio _configuracoes;
    private readonly IUsuarioAtual _usuarioAtual;
    private readonly NotificacaoOptions _opcoes;
    private readonly TimeProvider _relogio;
    private readonly ILogger<GeradorNotificacaoServico> _logger;

    public GeradorNotificacaoServico(
        IPendenciaRepositorio pendencias,
        INotificacaoServico notificacoes,
        IConfiguracaoNotificacaoRepositorio configuracoes,
        IUsuarioAtual usuarioAtual,
        IOptions<NotificacaoOptions> opcoes,
        TimeProvider relogio,
        ILogger<GeradorNotificacaoServico> logger)
    {
        _pendencias = pendencias;
        _notificacoes = notificacoes;
        _configuracoes = configuracoes;
        _usuarioAtual = usuarioAtual;
        _opcoes = opcoes.Value;
        _relogio = relogio;
        _logger = logger;
    }

    public Task<ResultadoSincronizacao> GerarBoletosAsync(CancellationToken cancelamento = default) =>
        ExecutarAsync("boletos", TiposBoleto, cancelamento, VerificarBoletosAsync);

    public Task<ResultadoSincronizacao> GerarContasReceberAsync(CancellationToken cancelamento = default) =>
        ExecutarAsync("contas a receber", TiposContasReceber, cancelamento, VerificarContasReceberAsync);

    public Task<ResultadoSincronizacao> GerarEstoqueAsync(CancellationToken cancelamento = default) =>
        ExecutarAsync("estoque", TiposEstoque, cancelamento, VerificarEstoqueAsync);

    public Task<ResultadoSincronizacao> GerarAniversariantesAsync(CancellationToken cancelamento = default) =>
        ExecutarAsync("aniversariantes", TiposAniversario, cancelamento, VerificarAniversariantesAsync);

    public Task<ResultadoSincronizacao> GerarTodasAsync(CancellationToken cancelamento = default) =>
        ExecutarAsync(
            "todas",
            TiposBoleto.Concat(TiposContasReceber).Concat(TiposEstoque).Concat(TiposAniversario).ToArray(),
            cancelamento,
            TodasAsVerificacoes());

    public async Task<IReadOnlyList<EventoNotificacao>> ListarAvisosAtuaisAsync(CancellationToken cancelamento = default) =>
        (await ListarEventosAsync(TodasAsVerificacoes(), cancelamento)).Where(e => e.Avisar).ToList();

    private Func<DateOnly, ConfiguracaoNotificacao, CancellationToken, Task<IEnumerable<EventoNotificacao>>>[] TodasAsVerificacoes() =>
        new[] { VerificarBoletosAsync, VerificarContasReceberAsync, VerificarEstoqueAsync, VerificarAniversariantesAsync };

    private async Task<ResultadoSincronizacao> ExecutarAsync(
        string verificacao,
        TipoNotificacao[] tipos,
        CancellationToken cancelamento,
        params Func<DateOnly, ConfiguracaoNotificacao, CancellationToken, Task<IEnumerable<EventoNotificacao>>>[] verificacoes)
    {
        // Sem usuário as consultas voltariam vazias em silêncio, escondendo o erro de quem chamou.
        var usuarioId = _usuarioAtual.Id
            ?? throw new UnauthorizedAccessException("Usuário não identificado.");

        try
        {
            var eventos = await ListarEventosAsync(verificacoes, cancelamento);
            var resultado = await _notificacoes.SincronizarAsync(tipos, eventos, cancelamento);

            // Sem novidade fica só em Debug: seriam linhas iguais para cada conta, a cada intervalo.
            var mudou = resultado.Criadas + resultado.Atualizadas + resultado.Resolvidas > 0;
            _logger.Log(
                mudou ? LogLevel.Information : LogLevel.Debug,
                "Notificações ({Verificacao}) do usuário {UsuarioId}: {Criadas} criadas, {Atualizadas} atualizadas, " +
                "{Resolvidas} resolvidas, {Ignoradas} ignoradas",
                verificacao, usuarioId, resultado.Criadas, resultado.Atualizadas, resultado.Resolvidas, resultado.Ignoradas);

            return resultado;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Só o tipo do erro: a mensagem poderia trazer dados da loja. Quem chamou recebe a exceção.
            _logger.LogError(
                "Falha ao gerar notificações ({Verificacao}) do usuário {UsuarioId}. Tipo da exceção: {TipoExcecao}",
                verificacao, usuarioId, ex.GetType().Name);
            throw;
        }
    }

    /// <summary>Todas as pendências, marcando em Avisar as que as preferências do usuário permitem.</summary>
    private async Task<List<EventoNotificacao>> ListarEventosAsync(
        Func<DateOnly, ConfiguracaoNotificacao, CancellationToken, Task<IEnumerable<EventoNotificacao>>>[] verificacoes,
        CancellationToken cancelamento)
    {
        // Uma data só para toda a execução, mesmo que ela passe da meia-noite.
        var hoje = _opcoes.DataLocal(_relogio.GetUtcNow().UtcDateTime);

        // Lida uma vez por execução. Quem nunca configurou segue o padrão, sem gravar nada aqui.
        var configuracao = await _configuracoes.ObterAsync(cancelamento) ?? new ConfiguracaoNotificacao();

        // Em sequência: o DbContext não aceita consultas simultâneas.
        var eventos = new List<EventoNotificacao>();
        foreach (var verificar in verificacoes)
            eventos.AddRange(await verificar(hoje, configuracao, cancelamento));

        // As pendências de avisos desligados também seguem adiante: sem elas, a sincronização
        // entenderia que acabaram e marcaria como resolvidos os avisos que já existem.
        return eventos
            .Select(e => e with { Avisar = e.Avisar && configuracao.Notifica(e.Tipo) })
            .ToList();
    }

    /// <summary>
    /// Sempre a maior antecedência possível: quem diminui os dias não pode ter como resolvido
    /// um aviso criado antes, cuja conta continua em aberto.
    /// </summary>
    private static DateOnly LimiteDaBusca(DateOnly hoje) =>
        hoje.AddDays(ConfiguracaoNotificacao.AntecedenciaMaxima);

    private async Task<IEnumerable<EventoNotificacao>> VerificarBoletosAsync(
        DateOnly hoje, ConfiguracaoNotificacao configuracao, CancellationToken cancelamento)
    {
        var boletos = await _pendencias.ListarBoletosAsync(LimiteDaBusca(hoje), cancelamento);
        var avisarAte = hoje.AddDays(configuracao.DiasAntecedenciaBoletos);

        return boletos.Select(b => b.DataVencimento < hoje
            ? new EventoNotificacao(
                TipoNotificacao.BoletoVencido, PrioridadeNotificacao.Urgente, "Boleto vencido",
                $"O boleto do fornecedor {b.Fornecedor} venceu em {Data(b.DataVencimento)} e ainda está pendente.",
                $"BOLETO_VENCIDO_{b.PedidoId}", b.PedidoId, ModuloCompras)
            : new EventoNotificacao(
                TipoNotificacao.BoletoAVencer, PrioridadeNotificacao.Atencao, "Boleto a vencer",
                $"O boleto do fornecedor {b.Fornecedor}, no valor de {Valor(b.Valor)}, vence em {Data(b.DataVencimento)}.",
                $"BOLETO_AVENCER_{b.PedidoId}", b.PedidoId, ModuloCompras,
                Avisar: b.DataVencimento <= avisarAte));
    }

    private async Task<IEnumerable<EventoNotificacao>> VerificarContasReceberAsync(
        DateOnly hoje, ConfiguracaoNotificacao configuracao, CancellationToken cancelamento)
    {
        var parcelas = await _pendencias.ListarParcelasAsync(LimiteDaBusca(hoje), cancelamento);
        var avisarAte = hoje.AddDays(configuracao.DiasAntecedenciaContasReceber);

        return parcelas.Select(p =>
        {
            var cliente = p.Cliente is null ? "Um cliente não identificado" : $"O cliente {p.Cliente}";

            return p.DataVencimento < hoje
                ? new EventoNotificacao(
                    TipoNotificacao.PagamentoAtrasado, PrioridadeNotificacao.Urgente, "Pagamento atrasado",
                    $"{cliente} possui um pagamento pendente de {Valor(p.Saldo)}, vencido em {Data(p.DataVencimento)}.",
                    $"PAGAMENTO_ATRASADO_{p.ParcelaId}", p.ParcelaId, ModuloRecebimentos)
                : new EventoNotificacao(
                    TipoNotificacao.ClienteAPagar, PrioridadeNotificacao.Atencao, "Pagamento próximo",
                    $"{cliente} possui pagamento de {Valor(p.Saldo)} previsto para {Data(p.DataVencimento)}.",
                    $"CLIENTE_APAGAR_{p.ParcelaId}", p.ParcelaId, ModuloRecebimentos,
                    Avisar: p.DataVencimento <= avisarAte);
        });
    }

    private async Task<IEnumerable<EventoNotificacao>> VerificarEstoqueAsync(
        DateOnly hoje, ConfiguracaoNotificacao configuracao, CancellationToken cancelamento)
    {
        var produtos = await _pendencias.ListarProdutosEmFaltaAsync(cancelamento);

        return produtos.Select(p => p.Quantidade <= 0
            ? new EventoNotificacao(
                TipoNotificacao.ProdutoEsgotado, PrioridadeNotificacao.Urgente, "Produto esgotado",
                $"O produto {p.Nome} está esgotado. Verifique a necessidade de reposição.",
                $"PRODUTO_ESGOTADO_{p.ProdutoId}", p.ProdutoId, ModuloEstoque)
            : new EventoNotificacao(
                TipoNotificacao.EstoqueBaixo, PrioridadeNotificacao.Atencao, "Estoque baixo",
                $"O produto {p.Nome} possui apenas {p.Quantidade} " +
                (p.Quantidade == 1 ? "unidade disponível." : "unidades disponíveis."),
                $"ESTOQUE_BAIXO_{p.ProdutoId}", p.ProdutoId, ModuloEstoque));
    }

    private async Task<IEnumerable<EventoNotificacao>> VerificarAniversariantesAsync(
        DateOnly hoje, ConfiguracaoNotificacao configuracao, CancellationToken cancelamento)
    {
        var clientes = await _pendencias.ListarAniversariantesAsync(hoje, cancelamento);

        return clientes.Select(c => new EventoNotificacao(
            TipoNotificacao.AniversarioCliente, PrioridadeNotificacao.Informativa, "Aniversário de cliente",
            $"Hoje é aniversário de {c.Nome}.",
            $"ANIVERSARIO_{c.ClienteId}_{hoje.Year}", c.ClienteId, ModuloClientes, UmaVezSo: true));
    }

    // Formato brasileiro fixo: no servidor o idioma do sistema pode ser outro.
    private static readonly NumberFormatInfo Moeda = new()
    {
        NumberDecimalSeparator = ",",
        NumberGroupSeparator = ".",
        NumberDecimalDigits = 2
    };

    private static string Valor(decimal valor) => "R$ " + valor.ToString("N", Moeda);

    private static string Data(DateOnly data) => data.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
}
