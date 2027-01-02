using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

public interface IEnvioEmailRepositorio
{
    /// <summary>Registro do usuário atual para o dia, ou nulo se nada foi tentado.</summary>
    Task<EnvioEmail?> ObterAsync(TipoEmail tipo, DateOnly dataReferencia, CancellationToken cancelamento = default);

    /// <summary>Últimos registros do usuário atual, do dia mais novo para o mais antigo.</summary>
    Task<List<EnvioEmail>> ListarRecentesAsync(
        TipoEmail tipo, int quantidade, CancellationToken cancelamento = default);

    void Adicionar(EnvioEmail envio);

    /// <summary>
    /// O provedor avisou que a mensagem chegou. Não depende de login: quem identifica o registro é o
    /// identificador que o provedor deu. Só muda um envio que estava aceito.
    /// </summary>
    Task ConfirmarEntregaAsync(string identificador, DateTime em);

    /// <summary>O provedor aceitou, mas depois avisou que não conseguiu entregar. Mesmas regras da entrega.</summary>
    Task RegistrarRecusaAsync(string identificador, string motivo);
}
