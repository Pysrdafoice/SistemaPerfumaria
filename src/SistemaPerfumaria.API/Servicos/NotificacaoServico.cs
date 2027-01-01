using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Mapeamentos;
using SistemaPerfumaria.API.Middlewares;

namespace SistemaPerfumaria.API.Servicos;

public class NotificacaoServico : INotificacaoServico
{
    private const int MaximoDeTentativas = 3;
    private const int TamanhoMaximoPagina = 100;
    private const int UltimaPagina = 1_000_000;

    private readonly INotificacaoRepositorio _notificacoes;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
    private readonly TimeProvider _relogio;

    public NotificacaoServico(
        INotificacaoRepositorio notificacoes,
        IUnidadeDeTrabalho unidadeDeTrabalho,
        TimeProvider relogio)
    {
        _notificacoes = notificacoes;
        _unidadeDeTrabalho = unidadeDeTrabalho;
        _relogio = relogio;
    }

    private DateTime AgoraUtc => _relogio.GetUtcNow().UtcDateTime;

    public async Task<PaginaDto<NotificacaoDto>> ListarAsync(
        NotificacaoFiltroDto filtro, CancellationToken cancelamento = default)
    {
        var (pagina, tamanho) = LimitarPagina(filtro.Pagina, filtro.TamanhoPagina);
        filtro.Pagina = pagina;
        filtro.TamanhoPagina = tamanho;

        var (itens, total) = await _notificacoes.ListarAsync(filtro, cancelamento);
        return ParaPagina(itens, total, pagina, tamanho);
    }

    public async Task<PaginaDto<NotificacaoDto>> ListarNaoLidasAsync(
        int pagina, int tamanhoPagina, CancellationToken cancelamento = default)
    {
        (pagina, tamanhoPagina) = LimitarPagina(pagina, tamanhoPagina);

        var (itens, total) = await _notificacoes.ListarNaoLidasAsync(pagina, tamanhoPagina, cancelamento);
        return ParaPagina(itens, total, pagina, tamanhoPagina);
    }

    public async Task<ContadorNotificacoesDto> ContarNaoLidasAsync(CancellationToken cancelamento = default) =>
        new(await _notificacoes.ContarNaoLidasAsync(cancelamento));

    public async Task<NotificacaoDto> ObterPorIdAsync(int id, CancellationToken cancelamento = default) =>
        (await ObterOuFalharAsync(id, cancelamento)).ParaDto();

    public async Task MarcarComoLidaAsync(int id, CancellationToken cancelamento = default)
    {
        // Nenhuma linha alterada: ou já estava lida (e a data original fica), ou não existe para o usuário.
        if (await _notificacoes.MarcarComoLidaAsync(id, AgoraUtc, cancelamento) == 0)
            await ObterOuFalharAsync(id, cancelamento);
    }

    public async Task MarcarTodasComoLidasAsync(CancellationToken cancelamento = default) =>
        await _notificacoes.MarcarTodasComoLidasAsync(AgoraUtc, cancelamento);

    public async Task ResolverAsync(int id, CancellationToken cancelamento = default)
    {
        if (await _notificacoes.ResolverAsync(id, AgoraUtc, cancelamento) == 0)
            await ObterOuFalharAsync(id, cancelamento);
    }

    public async Task<bool> CriarAsync(EventoNotificacao evento, CancellationToken cancelamento = default)
    {
        Validar(evento);

        var existentes = await _notificacoes.ListarChavesExistentesAsync(
            new[] { evento.Chave }, evento.UmaVezSo, cancelamento);
        if (existentes.Count > 0)
            return false;

        _notificacoes.Adicionar(ParaEntidade(evento, AgoraUtc));

        try
        {
            await _unidadeDeTrabalho.SalvarAsync(cancelamento);
            return true;
        }
        catch (ConflitoDeDadosException)
        {
            _notificacoes.DescartarAlteracoes();

            // Outra execução criou o mesmo evento entre a consulta e a gravação.
            existentes = await _notificacoes.ListarChavesExistentesAsync(
                new[] { evento.Chave }, incluirResolvidas: true, cancelamento);
            if (existentes.Count > 0)
                return false;

            throw;
        }
    }

    public async Task<ResultadoSincronizacao> SincronizarAsync(
        IReadOnlyCollection<TipoNotificacao> tipos,
        IReadOnlyCollection<EventoNotificacao> eventos,
        CancellationToken cancelamento = default)
    {
        foreach (var evento in eventos)
        {
            Validar(evento);
            if (!tipos.Contains(evento.Tipo))
                throw new InvalidOperationException("O evento não pertence aos tipos sincronizados.");
        }

        for (var tentativa = 1; ; tentativa++)
        {
            try
            {
                return await TentarSincronizarAsync(tipos, eventos, cancelamento);
            }
            catch (ConflitoDeDadosException) when (tentativa < MaximoDeTentativas)
            {
                // Outra execução gravou primeiro. Relê o que ela deixou e completa só o que faltar.
                _notificacoes.DescartarAlteracoes();
            }
        }
    }

    private async Task<ResultadoSincronizacao> TentarSincronizarAsync(
        IReadOnlyCollection<TipoNotificacao> tipos,
        IReadOnlyCollection<EventoNotificacao> eventos,
        CancellationToken cancelamento)
    {
        var agora = AgoraUtc;
        var ativas = (await _notificacoes.ListarAtivasAsync(tipos, cancelamento)).ToDictionary(n => n.ChaveEvento);

        var umaVezSo = eventos.Where(e => e.UmaVezSo && !ativas.ContainsKey(e.Chave)).Select(e => e.Chave).ToList();
        var jaAvisadas = umaVezSo.Count == 0
            ? new HashSet<string>()
            : (await _notificacoes.ListarChavesExistentesAsync(umaVezSo, incluirResolvidas: true, cancelamento)).ToHashSet();

        int criadas = 0, atualizadas = 0, resolvidas = 0, ignoradas = 0;

        foreach (var evento in eventos)
        {
            if (ativas.Remove(evento.Chave, out var existente))
            {
                // O saldo pode ter mudado, por exemplo. O texto acompanha, sem voltar a ser não lida.
                var mensagem = Cortar(evento.Mensagem);
                if (existente.Mensagem != mensagem)
                {
                    existente.Mensagem = mensagem;
                    atualizadas++;
                }
            }
            else if (evento.Avisar && !jaAvisadas.Contains(evento.Chave))
            {
                _notificacoes.Adicionar(ParaEntidade(evento, agora));
                criadas++;
            }
            else
            {
                ignoradas++;
            }
        }

        // O que sobrou não tem mais evento: a pendência acabou ou foi substituída por outra.
        foreach (var notificacao in ativas.Values)
        {
            notificacao.Resolvida = true;
            notificacao.DataResolucao = agora;
            resolvidas++;
        }

        if (criadas + atualizadas + resolvidas > 0)
            await _unidadeDeTrabalho.SalvarAsync(cancelamento);

        return new ResultadoSincronizacao(criadas, atualizadas, resolvidas, ignoradas);
    }

    private static void Validar(EventoNotificacao evento)
    {
        if (!Enum.IsDefined(evento.Tipo))
            throw new InvalidOperationException("O tipo da notificação é inválido.");

        if (!Enum.IsDefined(evento.Prioridade))
            throw new InvalidOperationException("A prioridade da notificação é inválida.");

        ValidarTexto(evento.Titulo, "título", NotificacaoConfiguracao.TamanhoTitulo);
        ValidarTexto(evento.Mensagem, "mensagem", int.MaxValue);
        ValidarTexto(evento.Chave, "chave do evento", NotificacaoConfiguracao.TamanhoChave);
        ValidarTexto(evento.ModuloOrigem, "módulo de origem", NotificacaoConfiguracao.TamanhoModulo);
    }

    private static void ValidarTexto(string? valor, string campo, int maximo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new InvalidOperationException($"Notificação sem {campo}.");

        if (valor.Length > maximo)
            throw new InvalidOperationException($"Notificação com {campo} acima de {maximo} caracteres.");
    }

    private static string Cortar(string mensagem) =>
        mensagem.Length > NotificacaoConfiguracao.TamanhoMensagem
            ? mensagem[..NotificacaoConfiguracao.TamanhoMensagem]
            : mensagem;

    private static Notificacao ParaEntidade(EventoNotificacao evento, DateTime agoraUtc) => new()
    {
        Titulo = evento.Titulo,
        Mensagem = Cortar(evento.Mensagem),
        Tipo = evento.Tipo,
        Prioridade = evento.Prioridade,
        ChaveEvento = evento.Chave,
        ReferenciaId = evento.ReferenciaId,
        ModuloOrigem = evento.ModuloOrigem,
        CriadoEm = agoraUtc
    };

    private static (int Pagina, int Tamanho) LimitarPagina(int pagina, int tamanho) =>
        (Math.Clamp(pagina, 1, UltimaPagina), Math.Clamp(tamanho, 1, TamanhoMaximoPagina));

    private static PaginaDto<NotificacaoDto> ParaPagina(
        IReadOnlyList<Notificacao> itens, int total, int pagina, int tamanho) =>
        new(itens.Select(n => n.ParaDto()).ToList(), pagina, tamanho, total, (total + tamanho - 1) / tamanho);

    private async Task<Notificacao> ObterOuFalharAsync(int id, CancellationToken cancelamento) =>
        await _notificacoes.ObterPorIdAsync(id, cancelamento)
        ?? throw new KeyNotFoundException($"Notificação {id} não encontrada.");
}
