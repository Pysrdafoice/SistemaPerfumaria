using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.API.Interfaces;

/// <summary>
/// Verifica as pendências do usuário atual e pede a criação ou a resolução das notificações.
/// Pode ser executado quantas vezes for preciso: não repete aviso.
/// </summary>
public interface IGeradorNotificacaoServico
{
    Task<ResultadoSincronizacao> GerarBoletosAsync(CancellationToken cancelamento = default);
    Task<ResultadoSincronizacao> GerarContasReceberAsync(CancellationToken cancelamento = default);
    Task<ResultadoSincronizacao> GerarEstoqueAsync(CancellationToken cancelamento = default);
    Task<ResultadoSincronizacao> GerarAniversariantesAsync(CancellationToken cancelamento = default);

    /// <summary>As quatro verificações, gravadas de uma vez.</summary>
    Task<ResultadoSincronizacao> GerarTodasAsync(CancellationToken cancelamento = default);

    /// <summary>
    /// O que há para avisar agora, já respeitando as preferências do usuário. Só consulta: não grava nada.
    /// </summary>
    Task<IReadOnlyList<EventoNotificacao>> ListarAvisosAtuaisAsync(CancellationToken cancelamento = default);
}
