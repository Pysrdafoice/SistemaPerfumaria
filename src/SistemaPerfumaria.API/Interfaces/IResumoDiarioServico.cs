using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

public interface IResumoDiarioServico
{
    /// <summary>
    /// Envia o resumo de hoje ao usuário atual, se ainda couber: no máximo um por dia, só para quem aceita
    /// e só quando há avisos. Pode ser chamado quantas vezes for preciso.
    /// </summary>
    /// <returns>Como terminou a tentativa, ou nulo se não havia o que enviar.</returns>
    Task<StatusEnvioEmail?> EnviarAsync(CancellationToken cancelamento = default);
}
