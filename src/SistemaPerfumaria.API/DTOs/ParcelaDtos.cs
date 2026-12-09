using System.ComponentModel.DataAnnotations;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.DTOs;

public record PagamentoDto(
    int Id,
    int ParcelaId,
    decimal Valor,
    FormaPagamento FormaPagamento,
    DateOnly DataPagamento,
    int UsuarioId,
    DateTime CriadoEm);

public record ParcelaDto(
    int Id,
    int VendaId,
    int Numero,
    decimal Valor,
    decimal ValorPago,
    decimal Saldo,
    DateOnly DataVencimento,
    SituacaoParcela Situacao,
    bool EmAtraso,
    IReadOnlyList<PagamentoDto> Pagamentos);

/// <summary>Linha da lista de contas a receber.</summary>
public record ContaReceberDto(
    int ParcelaId,
    int VendaId,
    int? ClienteId,
    string? ClienteNome,
    int Numero,
    decimal Valor,
    decimal ValorPago,
    decimal Saldo,
    DateOnly DataVencimento,
    SituacaoParcela Situacao,
    bool EmAtraso,
    int DiasEmAtraso);

public class PagamentoCriarDto
{
    // GUID gerado pelo cliente (Angular) para cada pagamento. Evita registrar o mesmo pagamento duas vezes.
    public Guid ChaveIdempotencia { get; set; }

    [Range(0.01, 99999999.99, ErrorMessage = "O valor do pagamento deve ser maior que zero.")]
    public decimal Valor { get; set; }

    [EnumDataType(typeof(FormaPagamento), ErrorMessage = "Forma de pagamento inválida.")]
    public FormaPagamento FormaPagamento { get; set; }

    // Se não for informada, vale a data de hoje. Não pode ser futura.
    public DateOnly? DataPagamento { get; set; }
}
