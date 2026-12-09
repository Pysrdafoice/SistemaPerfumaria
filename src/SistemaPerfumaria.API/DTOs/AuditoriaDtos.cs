using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.DTOs;

public record RegistroAuditoriaDto(
    int Id,
    DateTime CriadoEm,
    int? UsuarioId,
    string? UsuarioNome,
    AcaoAuditoria Acao,
    string Entidade,
    int? EntidadeId,
    string Descricao);
