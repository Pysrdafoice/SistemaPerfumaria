using System.Globalization;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Regras;
using SistemaPerfumaria.Aplicacao.DTOs;
using SistemaPerfumaria.Aplicacao.Interfaces;
using SistemaPerfumaria.Aplicacao.Mapeamentos;

namespace SistemaPerfumaria.Aplicacao.Servicos;

public class DespesaServico : IDespesaServico
{
    private readonly IDespesaRepositorio _despesas;
    private readonly IPedidoCompraRepositorio _pedidosCompra;
    private readonly IAuditoriaServico _auditoria;
    private readonly IUsuarioAtual _usuarioAtual;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public DespesaServico(
        IDespesaRepositorio despesas,
        IPedidoCompraRepositorio pedidosCompra,
        IAuditoriaServico auditoria,
        IUsuarioAtual usuarioAtual,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _despesas = despesas;
        _pedidosCompra = pedidosCompra;
        _auditoria = auditoria;
        _usuarioAtual = usuarioAtual;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task<IReadOnlyList<DespesaDto>> ListarAsync(
        DateOnly? de, DateOnly? ate, string? busca, int? limite)
    {
        var termo = string.IsNullOrWhiteSpace(busca) ? null : busca.Trim();
        var despesas = await _despesas.ListarAsync(de, ate, termo, Math.Clamp(limite ?? 100, 1, 500));

        return despesas.Select(d => d.ParaDto()).ToList();
    }

    public async Task<DespesaDto> ObterPorIdAsync(int id)
    {
        var despesa = await ObterOuFalharAsync(id);
        return despesa.ParaDto();
    }

    public async Task<DespesaDto> CriarAsync(DespesaSalvarDto dto)
    {
        var usuarioId = _usuarioAtual.Id
            ?? throw new UnauthorizedAccessException("Usuário não identificado.");

        var despesa = new Despesa { UsuarioId = usuarioId };
        Preencher(despesa, dto);

        _despesas.Adicionar(despesa);
        await _unidadeDeTrabalho.SalvarAsync();

        return despesa.ParaDto();
    }

    public async Task<DespesaDto> AtualizarAsync(int id, DespesaSalvarDto dto)
    {
        var despesa = await ObterOuFalharAsync(id);

        var valorAnterior = despesa.Valor;
        var dataAnterior = despesa.DataDespesa;

        Preencher(despesa, dto);

        var alteracoes = new List<string>();

        if (valorAnterior != despesa.Valor)
            alteracoes.Add($"valor de {FormatarValor(valorAnterior)} para {FormatarValor(despesa.Valor)}");

        if (dataAnterior != despesa.DataDespesa)
            alteracoes.Add($"data de {FormatarData(dataAnterior)} para {FormatarData(despesa.DataDespesa)}");

        // Valor e data mudam o saldo dos extratos, por isso ficam registrados.
        if (alteracoes.Count > 0)
            _auditoria.Registrar(
                AcaoAuditoria.AlteracaoDespesa,
                nameof(Despesa),
                despesa.Id,
                "Despesa alterada: " + string.Join("; ", alteracoes) + ".");

        await _unidadeDeTrabalho.SalvarAsync();

        return despesa.ParaDto();
    }

    public async Task ExcluirAsync(int id)
    {
        var despesa = await ObterOuFalharAsync(id);

        if (await _pedidosCompra.DespesaVeioDePedidoAsync(id))
            throw new InvalidOperationException(
                "Esta despesa veio de um pedido de compra e não pode ser excluída.");

        _auditoria.Registrar(
            AcaoAuditoria.ExclusaoDespesa,
            nameof(Despesa),
            despesa.Id,
            $"Despesa excluída: {despesa.Descricao} ({FormatarValor(despesa.Valor)}) de {FormatarData(despesa.DataDespesa)}.");

        _despesas.Remover(despesa);
        await _unidadeDeTrabalho.SalvarAsync();
    }

    private static void Preencher(Despesa despesa, DespesaSalvarDto dto)
    {
        var hoje = HorarioBrasil.Hoje(DateTime.UtcNow);
        var data = dto.DataDespesa ?? hoje;

        if (data > hoje)
            throw new InvalidOperationException("A data da despesa não pode ser futura.");

        despesa.Descricao = dto.Descricao.Trim();
        despesa.Valor = dto.Valor;
        despesa.DataDespesa = data;
        despesa.Observacao = string.IsNullOrWhiteSpace(dto.Observacao) ? null : dto.Observacao.Trim();
    }

    private static string FormatarValor(decimal valor) =>
        valor.ToString("0.00", CultureInfo.InvariantCulture);

    private static string FormatarData(DateOnly data) =>
        data.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task<Despesa> ObterOuFalharAsync(int id) =>
        await _despesas.ObterPorIdAsync(id)
        ?? throw new InvalidOperationException($"Despesa {id} não encontrada.");
}
