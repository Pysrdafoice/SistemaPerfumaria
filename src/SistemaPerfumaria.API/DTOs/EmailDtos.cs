using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.DTOs;

/// <summary>E-mail com versão em HTML e em texto simples. Uso interno: nenhum endpoint recebe este tipo.</summary>
public record MensagemEmail(string Para, string Assunto, string Html, string Texto);

/// <param name="Status">Enviado, FalhaTemporaria, Falhou ou Incerto.</param>
/// <param name="Identificador">Identificador dado pelo provedor, quando o envio foi aceito.</param>
/// <param name="Erro">Motivo curto, sem destinatário, conteúdo ou chave.</param>
/// <param name="Aguardar">Espera mínima pedida pelo provedor antes de tentar de novo.</param>
public record ResultadoEnvioEmail(
    StatusEnvioEmail Status, string? Identificador = null, string? Erro = null, TimeSpan? Aguardar = null);
