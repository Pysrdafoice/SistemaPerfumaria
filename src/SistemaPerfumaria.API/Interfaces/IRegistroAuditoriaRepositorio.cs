using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface IRegistroAuditoriaRepositorio
{
    Task<IReadOnlyList<RegistroAuditoria>> ListarAsync(string? entidade, int? entidadeId, int limite);
    void Adicionar(RegistroAuditoria registro);
}
