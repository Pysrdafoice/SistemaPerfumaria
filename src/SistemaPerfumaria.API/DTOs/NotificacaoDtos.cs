using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.DTOs;

public record NotificacaoDto(
    int Id,
    string Titulo,
    string Mensagem,
    TipoNotificacao Tipo,
    PrioridadeNotificacao Prioridade,
    bool Lida,
    DateTime DataCriacao,
    DateTime? DataLeitura,
    int? ReferenciaId,
    string ModuloOrigem,
    bool Resolvida,
    DateTime? DataResolucao);

public record ContadorNotificacoesDto(int NaoLidas);

public record PaginaDto<T>(
    IReadOnlyList<T> Itens,
    int Pagina,
    int TamanhoPagina,
    int TotalItens,
    int TotalPaginas);

/// <summary>Filtros e paginação da listagem. Filtro não informado não restringe.</summary>
public class NotificacaoFiltroDto
{
    /// <summary>1 = boleto a vencer, 2 = boleto vencido, 3 = cliente a pagar, 4 = pagamento atrasado,
    /// 5 = estoque baixo, 6 = produto esgotado, 7 = aniversário de cliente, 8 = aviso geral.</summary>
    public TipoNotificacao? Tipo { get; set; }

    /// <summary>1 = informativa, 2 = atenção, 3 = urgente.</summary>
    public PrioridadeNotificacao? Prioridade { get; set; }

    /// <summary>true = só as lidas; false = só as não lidas.</summary>
    public bool? Lida { get; set; }

    /// <summary>Página, começando em 1.</summary>
    public int Pagina { get; set; } = 1;

    /// <summary>Itens por página, de 1 a 100.</summary>
    public int TamanhoPagina { get; set; } = 20;
}

/// <summary>
/// Evento que deve virar notificação. Uso interno do servidor: nenhum endpoint recebe este tipo.
/// </summary>
/// <param name="UmaVezSo">Não avisa de novo mesmo que a notificação anterior já esteja resolvida.</param>
/// <param name="Avisar">Falso quando as preferências do usuário dispensam o aviso: a pendência existe, então
/// uma notificação já criada continua aberta, mas nenhuma nova é criada.</param>
public record EventoNotificacao(
    TipoNotificacao Tipo,
    PrioridadeNotificacao Prioridade,
    string Titulo,
    string Mensagem,
    string Chave,
    int? ReferenciaId,
    string ModuloOrigem,
    bool UmaVezSo = false,
    bool Avisar = true);

public record BoletoPendente(int PedidoId, string Fornecedor, decimal Valor, DateOnly DataVencimento);

public record ParcelaPendente(int ParcelaId, string? Cliente, decimal Saldo, DateOnly DataVencimento);

public record ProdutoEmFalta(int ProdutoId, string Nome, int Quantidade);

public record Aniversariante(int ClienteId, string Nome);
