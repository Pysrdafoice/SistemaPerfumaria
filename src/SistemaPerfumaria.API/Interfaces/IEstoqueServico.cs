using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

public interface IEstoqueServico
{
    Task<MovimentacaoEstoqueDto> RegistrarEntradaAsync(MovimentarEstoqueDto dto);
    Task<MovimentacaoEstoqueDto> RegistrarSaidaAsync(MovimentarEstoqueDto dto);
    Task<MovimentacaoEstoqueDto> RegistrarAjusteAsync(AjusteEstoqueDto dto);

    Task<IReadOnlyList<MovimentacaoEstoqueDto>> ListarMovimentacoesAsync(
        int? produtoId, TipoMovimentacaoEstoque? tipo, DateTime? de, DateTime? ate, int? limite);

    Task<MovimentacaoEstoqueDto> ObterMovimentacaoAsync(int id);
    Task<IReadOnlyList<AlertaEstoqueDto>> ListarAlertasAsync();
}
