using SistemaPerfumaria.Aplicacao.DTOs;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.Aplicacao.Mapeamentos;

public static class FinanceiroMapeamentoExtensoes
{
    public static DespesaDto ParaDto(this Despesa despesa) =>
        new(
            despesa.Id,
            despesa.Descricao,
            despesa.Valor,
            despesa.DataDespesa,
            despesa.Observacao,
            despesa.UsuarioId,
            despesa.CriadoEm);
}
