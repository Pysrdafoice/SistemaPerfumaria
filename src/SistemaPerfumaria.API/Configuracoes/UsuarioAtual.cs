using System.Security.Claims;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Configuracoes;

public class UsuarioAtual : IUsuarioAtual
{
    private readonly IHttpContextAccessor _acessor;
    private int? _idSemRequisicao;

    public UsuarioAtual(IHttpContextAccessor acessor)
    {
        _acessor = acessor;
    }

    private ClaimsPrincipal? Principal => _acessor.HttpContext?.User;

    public int? Id
    {
        get
        {
            // Em uma requisição só o token vale.
            if (_acessor.HttpContext is null)
                return _idSemRequisicao;

            var valor = Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? Principal?.FindFirst("sub")?.Value;

            return int.TryParse(valor, out var id) ? id : null;
        }
    }

    /// <summary>
    /// Define de quem é o escopo nas tarefas em segundo plano, que não têm token. Recusado em requisições.
    /// </summary>
    public void AssumirSemRequisicao(int usuarioId)
    {
        if (_acessor.HttpContext is not null)
            throw new InvalidOperationException("Em uma requisição, o usuário vem somente do token.");

        if (_idSemRequisicao is not null && _idSemRequisicao != usuarioId)
            throw new InvalidOperationException("Este escopo já pertence a outro usuário.");

        _idSemRequisicao = usuarioId;
    }

    public string? Nome =>
        Principal?.FindFirst("name")?.Value
        ?? Principal?.FindFirst(ClaimTypes.Name)?.Value;
}
