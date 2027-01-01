using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

// O isolamento por usuário vem do filtro global do AppDbContext, que também vale para ExecuteUpdate.
public class NotificacaoRepositorio : INotificacaoRepositorio
{
    private readonly AppDbContext _contexto;

    public NotificacaoRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    private IQueryable<Notificacao> NaoLidas =>
        _contexto.Notificacoes.AsNoTracking().Where(n => !n.Lida && !n.Resolvida);

    public async Task<(IReadOnlyList<Notificacao> Itens, int Total)> ListarAsync(
        NotificacaoFiltroDto filtro, CancellationToken cancelamento = default)
    {
        var consulta = _contexto.Notificacoes.AsNoTracking();

        if (filtro.Tipo.HasValue)
            consulta = consulta.Where(n => n.Tipo == filtro.Tipo);

        if (filtro.Prioridade.HasValue)
            consulta = consulta.Where(n => n.Prioridade == filtro.Prioridade);

        if (filtro.Lida.HasValue)
            consulta = consulta.Where(n => n.Lida == filtro.Lida);

        return await PaginarAsync(consulta, filtro.Pagina, filtro.TamanhoPagina, cancelamento);
    }

    public Task<(IReadOnlyList<Notificacao> Itens, int Total)> ListarNaoLidasAsync(
        int pagina, int tamanhoPagina, CancellationToken cancelamento = default) =>
        PaginarAsync(NaoLidas, pagina, tamanhoPagina, cancelamento);

    public async Task<int> ContarNaoLidasAsync(CancellationToken cancelamento = default) =>
        await NaoLidas.CountAsync(cancelamento);

    public async Task<Notificacao?> ObterPorIdAsync(int id, CancellationToken cancelamento = default) =>
        await _contexto.Notificacoes.AsNoTracking().FirstOrDefaultAsync(n => n.Id == id, cancelamento);

    public async Task<IReadOnlyList<Notificacao>> ListarAtivasAsync(
        IReadOnlyCollection<TipoNotificacao> tipos, CancellationToken cancelamento = default) =>
        await _contexto.Notificacoes
            .Where(n => !n.Resolvida && tipos.Contains(n.Tipo))
            .ToListAsync(cancelamento);

    public async Task<IReadOnlyList<string>> ListarChavesExistentesAsync(
        IReadOnlyCollection<string> chaves, bool incluirResolvidas, CancellationToken cancelamento = default) =>
        await _contexto.Notificacoes
            .Where(n => chaves.Contains(n.ChaveEvento) && (incluirResolvidas || !n.Resolvida))
            .Select(n => n.ChaveEvento)
            .Distinct()
            .ToListAsync(cancelamento);

    public void Adicionar(Notificacao notificacao) => _contexto.Notificacoes.Add(notificacao);

    public async Task<int> MarcarComoLidaAsync(
        int id, DateTime agoraUtc, CancellationToken cancelamento = default) =>
        await MarcarLidasAsync(_contexto.Notificacoes.Where(n => n.Id == id), agoraUtc, cancelamento);

    public async Task<int> MarcarTodasComoLidasAsync(
        DateTime agoraUtc, CancellationToken cancelamento = default) =>
        await MarcarLidasAsync(_contexto.Notificacoes, agoraUtc, cancelamento);

    public async Task<int> ResolverAsync(
        int id, DateTime agoraUtc, CancellationToken cancelamento = default) =>
        await _contexto.Notificacoes
            .Where(n => n.Id == id && !n.Resolvida)
            .ExecuteUpdateAsync(s => s
                .SetProperty(n => n.Resolvida, true)
                .SetProperty(n => n.DataResolucao, agoraUtc), cancelamento);

    public void DescartarAlteracoes()
    {
        foreach (var entrada in _contexto.ChangeTracker.Entries<Notificacao>().ToList())
            entrada.State = EntityState.Detached;
    }

    private static Task<int> MarcarLidasAsync(
        IQueryable<Notificacao> consulta, DateTime agoraUtc, CancellationToken cancelamento) =>
        consulta
            .Where(n => !n.Lida)
            .ExecuteUpdateAsync(s => s
                .SetProperty(n => n.Lida, true)
                .SetProperty(n => n.DataLeitura, agoraUtc), cancelamento);

    private static async Task<(IReadOnlyList<Notificacao> Itens, int Total)> PaginarAsync(
        IQueryable<Notificacao> consulta, int pagina, int tamanhoPagina, CancellationToken cancelamento)
    {
        var total = await consulta.CountAsync(cancelamento);
        var itens = await consulta
            .OrderByDescending(n => n.CriadoEm)
            .ThenByDescending(n => n.Id)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync(cancelamento);

        return (itens, total);
    }
}
