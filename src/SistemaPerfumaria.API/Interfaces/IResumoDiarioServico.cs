using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.API.Interfaces;

public interface IResumoDiarioServico
{
    /// <summary>
    /// Envia o resumo de hoje ao usuário atual, se ainda couber: no máximo um por dia, só para quem aceita
    /// e só quando há avisos. Pode ser chamado quantas vezes for preciso.
    /// </summary>
    /// <returns>Como terminou a tentativa, ou nulo se não havia o que enviar.</returns>
    Task<ResultadoEnvioEmail?> EnviarAsync(CancellationToken cancelamento = default);

    /// <summary>Configuração do envio e os últimos resumos do usuário atual, do mais novo para o mais antigo.</summary>
    Task<PainelResumoDto> ObterPainelAsync(CancellationToken cancelamento = default);
}
