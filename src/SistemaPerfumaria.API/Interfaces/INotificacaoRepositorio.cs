using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

/// <summary>Todas as operações alcançam somente as notificações do usuário atual.</summary>
public interface INotificacaoRepositorio
{
    Task<(IReadOnlyList<Notificacao> Itens, int Total)> ListarAsync(
        NotificacaoFiltroDto filtro, CancellationToken cancelamento = default);

    /// <summary>Não lidas de pendências que ainda existem: é o que o sino mostra.</summary>
    Task<(IReadOnlyList<Notificacao> Itens, int Total)> ListarNaoLidasAsync(
        int pagina, int tamanhoPagina, CancellationToken cancelamento = default);

    Task<int> ContarNaoLidasAsync(CancellationToken cancelamento = default);
    Task<Notificacao?> ObterPorIdAsync(int id, CancellationToken cancelamento = default);

    /// <summary>Notificações não resolvidas dos tipos informados, rastreadas para alteração.</summary>
    Task<IReadOnlyList<Notificacao>> ListarAtivasAsync(
        IReadOnlyCollection<TipoNotificacao> tipos, CancellationToken cancelamento = default);

    /// <summary>Quais destas chaves já geraram notificação. Serve para evitar duplicidade.</summary>
    Task<IReadOnlyList<string>> ListarChavesExistentesAsync(
        IReadOnlyCollection<string> chaves, bool incluirResolvidas, CancellationToken cancelamento = default);

    void Adicionar(Notificacao notificacao);

    // As operações abaixo gravam na hora, em um único UPDATE, sem passar pela unidade de trabalho.
    // Repetir não muda a data já registrada. Devolvem quantas linhas mudaram.

    Task<int> MarcarComoLidaAsync(int id, DateTime agoraUtc, CancellationToken cancelamento = default);
    Task<int> MarcarTodasComoLidasAsync(DateTime agoraUtc, CancellationToken cancelamento = default);
    Task<int> ResolverAsync(int id, DateTime agoraUtc, CancellationToken cancelamento = default);

    /// <summary>Esquece as notificações preparadas e não gravadas, para tentar de novo após um conflito.</summary>
    void DescartarAlteracoes();
}
