using System.Globalization;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Mapeamentos;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Regras;

namespace SistemaPerfumaria.API.Servicos;

public class ParcelaServico : IParcelaServico
{
    private readonly IParcelaRepositorio _parcelas;
    private readonly IPagamentoRepositorio _pagamentos;
    private readonly IAuditoriaServico _auditoria;
    private readonly IUsuarioAtual _usuarioAtual;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public ParcelaServico(
        IParcelaRepositorio parcelas,
        IPagamentoRepositorio pagamentos,
        IAuditoriaServico auditoria,
        IUsuarioAtual usuarioAtual,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _parcelas = parcelas;
        _pagamentos = pagamentos;
        _auditoria = auditoria;
        _usuarioAtual = usuarioAtual;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task<IReadOnlyList<ContaReceberDto>> ListarAsync(
        int? clienteId,
        SituacaoParcela? situacao,
        bool somenteVencidas,
        DateOnly? vencimentoDe,
        DateOnly? vencimentoAte,
        int? limite)
    {
        var hoje = HorarioBrasil.Hoje(DateTime.UtcNow);

        var parcelas = await _parcelas.ListarAsync(
            clienteId, situacao, somenteVencidas, hoje, vencimentoDe, vencimentoAte,
            Math.Clamp(limite ?? 100, 1, 500));

        return parcelas.Select(p => p.ParaContaReceberDto(hoje)).ToList();
    }

    public async Task<ParcelaDto> ObterPorIdAsync(int id)
    {
        var parcela = await ObterParcelaOuFalharAsync(id);
        return parcela.ParaDto(HorarioBrasil.Hoje(DateTime.UtcNow));
    }

    public async Task<ResultadoIdempotente<ParcelaDto>> RegistrarPagamentoAsync(
        int parcelaId, PagamentoCriarDto dto)
    {
        var usuarioId = _usuarioAtual.Id
            ?? throw new UnauthorizedAccessException("Usuário não identificado.");

        if (dto.ChaveIdempotencia == Guid.Empty)
            throw new InvalidOperationException(
                "Informe a chave de idempotência (um GUID gerado para cada pagamento).");

        var hoje = HorarioBrasil.Hoje(DateTime.UtcNow);

        // Mesma chave: o pagamento já foi registrado. Devolve a parcela, sem registrar de novo.
        var existente = await _pagamentos.ObterPorChaveAsync(dto.ChaveIdempotencia);
        if (existente is not null)
        {
            var parcelaDoPagamento = await ObterParcelaOuFalharAsync(existente.ParcelaId);
            return new ResultadoIdempotente<ParcelaDto>(parcelaDoPagamento.ParaDto(hoje), false);
        }

        var parcela = await ObterParcelaOuFalharAsync(parcelaId);

        var dataPagamento = dto.DataPagamento ?? hoje;
        if (dataPagamento > hoje)
            throw new InvalidOperationException("A data do pagamento não pode ser futura.");

        // A própria parcela valida o valor (maior que zero, sem passar do saldo, não cancelada).
        parcela.RegistrarPagamento(dto.Valor);

        parcela.Pagamentos.Add(new Pagamento
        {
            Valor = dto.Valor,
            Forma = dto.FormaPagamento,
            DataPagamento = dataPagamento,
            ChaveIdempotencia = dto.ChaveIdempotencia,
            UsuarioId = usuarioId
        });

        parcela.Venda.AtualizarSituacao();

        _auditoria.Registrar(
            AcaoAuditoria.PagamentoParcela,
            nameof(Parcela),
            parcela.Id,
            $"Pagamento de {dto.Valor.ToString("0.00", CultureInfo.InvariantCulture)} " +
            $"({dto.FormaPagamento}) na parcela {parcela.Numero} da venda {parcela.VendaId}.");

        await _unidadeDeTrabalho.SalvarAsync();

        return new ResultadoIdempotente<ParcelaDto>(parcela.ParaDto(hoje), true);
    }

    private async Task<Parcela> ObterParcelaOuFalharAsync(int id) =>
        await _parcelas.ObterPorIdAsync(id)
        ?? throw new InvalidOperationException($"Parcela {id} não encontrada.");
}
