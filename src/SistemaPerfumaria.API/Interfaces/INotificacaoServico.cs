using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

public interface INotificacaoServico
{
    Task<PaginaDto<NotificacaoDto>> ListarAsync(NotificacaoFiltroDto filtro, CancellationToken cancelamento = default);
    Task<PaginaDto<NotificacaoDto>> ListarNaoLidasAsync(int pagina, int tamanhoPagina, CancellationToken cancelamento = default);
    Task<ContadorNotificacoesDto> ContarNaoLidasAsync(CancellationToken cancelamento = default);
    Task<NotificacaoDto> ObterPorIdAsync(int id, CancellationToken cancelamento = default);
    Task MarcarComoLidaAsync(int id, CancellationToken cancelamento = default);
    Task MarcarTodasComoLidasAsync(CancellationToken cancelamento = default);

    /// <summary>Cria a notificação de um evento avulso. Devolve false se ela já existia.</summary>
    Task<bool> CriarAsync(EventoNotificacao evento, CancellationToken cancelamento = default);

    Task ResolverAsync(int id, CancellationToken cancelamento = default);

    /// <summary>
    /// Deixa as notificações dos tipos informados iguais aos eventos que existem agora: cria as que
    /// faltam, atualiza o texto das que mudaram e resolve as que não têm mais evento. Grava tudo junto.
    /// </summary>
    Task<ResultadoSincronizacao> SincronizarAsync(
        IReadOnlyCollection<TipoNotificacao> tipos,
        IReadOnlyCollection<EventoNotificacao> eventos,
        CancellationToken cancelamento = default);
}

/// <param name="Criadas">Avisos novos.</param>
/// <param name="Atualizadas">Avisos abertos cujo texto mudou.</param>
/// <param name="Resolvidas">Avisos cuja pendência acabou.</param>
/// <param name="Ignoradas">
/// Pendências sem aviso aberto que não geraram um: desligadas ou fora do prazo escolhido nas preferências,
/// ou já avisadas quando o evento só pode avisar uma vez.
/// </param>
public record ResultadoSincronizacao(int Criadas, int Atualizadas, int Resolvidas, int Ignoradas = 0);
