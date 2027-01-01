using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Entidades;

/// <summary>
/// Aviso de uma pendência da loja. Nunca é apagado: quando a pendência acaba, fica como resolvido.
/// A data de criação é o CriadoEm da base.
/// </summary>
public class Notificacao : EntidadeDeUsuarioBase
{
    public string Titulo { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
    public TipoNotificacao Tipo { get; set; }
    public PrioridadeNotificacao Prioridade { get; set; }

    /// <summary>
    /// Identifica o evento (ex.: BOLETO_VENCIDO_12). Cada usuário tem no máximo uma notificação
    /// não resolvida por chave; depois de resolvida, o mesmo evento pode gerar outra.
    /// </summary>
    public string ChaveEvento { get; set; } = string.Empty;

    /// <summary>Id do pedido, parcela, produto ou cliente, conforme o tipo.</summary>
    public int? ReferenciaId { get; set; }
    public string ModuloOrigem { get; set; } = string.Empty;

    public bool Lida { get; set; }
    public DateTime? DataLeitura { get; set; }

    public bool Resolvida { get; set; }
    public DateTime? DataResolucao { get; set; }
}
