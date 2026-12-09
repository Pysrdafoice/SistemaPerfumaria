using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Mapeamentos;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Servicos;

public class AuditoriaServico : IAuditoriaServico
{
    private readonly IRegistroAuditoriaRepositorio _registros;
    private readonly IUsuarioAtual _usuarioAtual;

    public AuditoriaServico(IRegistroAuditoriaRepositorio registros, IUsuarioAtual usuarioAtual)
    {
        _registros = registros;
        _usuarioAtual = usuarioAtual;
    }

    public void Registrar(AcaoAuditoria acao, string entidade, int? entidadeId, string descricao)
    {
        _registros.Adicionar(new RegistroAuditoria
        {
            UsuarioId = _usuarioAtual.Id,
            Acao = acao,
            Entidade = entidade,
            EntidadeId = entidadeId,
            Descricao = descricao.Length > 500 ? descricao[..500] : descricao
        });
    }

    public async Task<IReadOnlyList<RegistroAuditoriaDto>> ListarAsync(
        string? entidade, int? entidadeId, int? limite)
    {
        var termo = string.IsNullOrWhiteSpace(entidade) ? null : entidade.Trim();
        var registros = await _registros.ListarAsync(termo, entidadeId, Math.Clamp(limite ?? 100, 1, 500));

        return registros.Select(r => r.ParaDto()).ToList();
    }
}
