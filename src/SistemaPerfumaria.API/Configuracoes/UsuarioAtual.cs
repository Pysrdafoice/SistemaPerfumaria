using System.Security.Claims;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Configuracoes;

public class UsuarioAtual : IUsuarioAtual
{
    private readonly IHttpContextAccessor _acessor;

    public UsuarioAtual(IHttpContextAccessor acessor)
    {
        _acessor = acessor;
    }

    private ClaimsPrincipal? Principal => _acessor.HttpContext?.User;

    public int? Id
    {
        get
        {
            var valor = Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? Principal?.FindFirst("sub")?.Value;

            return int.TryParse(valor, out var id) ? id : null;
        }
    }

    public string? Nome =>
        Principal?.FindFirst("name")?.Value
        ?? Principal?.FindFirst(ClaimTypes.Name)?.Value;
}
