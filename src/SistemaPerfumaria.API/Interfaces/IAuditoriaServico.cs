using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

public interface IAuditoriaServico
{
    /// <summary>
    /// Prepara o registro de auditoria, sem gravar. Ele é salvo junto com a operação,
    /// quando a unidade de trabalho for salva.
    /// </summary>
    void Registrar(AcaoAuditoria acao, string entidade, int? entidadeId, string descricao);

    Task<IReadOnlyList<RegistroAuditoriaDto>> ListarAsync(string? entidade, int? entidadeId, int? limite);
}
