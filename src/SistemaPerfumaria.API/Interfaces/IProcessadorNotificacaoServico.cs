using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

/// <summary>
/// Trabalha para todas as contas ativas, sem depender de requisição. Não conhece o agendamento:
/// hoje quem chama é o NotificacaoBackgroundService, e um worker ou agendador externo pode chamar igual.
/// </summary>
public interface IProcessadorNotificacaoServico
{
    /// <summary>Gera as notificações.</summary>
    Task<ResultadoProcessamento> ProcessarTodosAsync(CancellationToken cancelamento = default);

    /// <summary>
    /// Envia os resumos diários que faltam. Não faz nada com o envio desligado, antes do horário
    /// ou sem a configuração de e-mail.
    /// </summary>
    Task<ResultadoResumos> EnviarResumosAsync(
        OrigemExecucao origem = OrigemExecucao.Automatica, CancellationToken cancelamento = default);
}

public record ResultadoProcessamento(
    int Usuarios, int Falhas, int Criadas, int Atualizadas, int Resolvidas, int Ignoradas);

/// <param name="Enviados">Aceitos pelo Brevo.</param>
/// <param name="NaoEnviados">Tentativas que falharam ou ficaram sem resposta.</param>
/// <param name="Ignorados">Contas sem nada a enviar ou fora da lista autorizada.</param>
public record ResultadoResumos(int Enviados, int NaoEnviados, int Simulados = 0, int Ignorados = 0);
