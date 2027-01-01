using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.API.Interfaces;

/// <summary>Preferências de notificação do usuário autenticado.</summary>
public interface IConfiguracaoNotificacaoServico
{
    /// <summary>Devolve as preferências, criando as padrão no primeiro acesso.</summary>
    Task<ConfiguracaoNotificacaoDto> ObterAsync(CancellationToken cancelamento = default);
    Task<ConfiguracaoNotificacaoDto> AtualizarAsync(
        ConfiguracaoNotificacaoAtualizarDto dto, CancellationToken cancelamento = default);
    Task<ConfiguracaoNotificacaoDto> RestaurarPadraoAsync(CancellationToken cancelamento = default);
}
