using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface IConfiguracaoNotificacaoRepositorio
{
    /// <summary>Nulo quando o usuário atual ainda não tem configuração gravada.</summary>
    Task<ConfiguracaoNotificacao?> ObterAsync(CancellationToken cancelamento = default);
    void Adicionar(ConfiguracaoNotificacao configuracao);

    /// <summary>Esquece uma configuração cuja gravação falhou.</summary>
    void Descartar(ConfiguracaoNotificacao configuracao);
}
