namespace SistemaPerfumaria.API.Configuracoes;

public static class PoliticasDeLimite
{
    /// <summary>Limita tentativas de login e cadastro por IP.</summary>
    public const string Autenticacao = "autenticacao";

    public const int TentativasDeAcessoPorMinuto = 10;
    public const int RequisicoesSemLoginPorMinuto = 120;
    /// <summary>Folgado de propósito: uma lista de produtos busca uma foto por linha.</summary>
    public const int RequisicoesPorContaPorMinuto = 600;

    /// <summary>
    /// No Render a conexão chega de um proxy interno, que muda a cada pedido. O Cloudflare, na entrada,
    /// informa o IP real em CF-Connecting-IP e substitui o que o visitante tentar enviar nesse cabeçalho.
    /// </summary>
    public static string IpDoVisitante(HttpContext contexto)
    {
        var ip = contexto.Request.Headers["CF-Connecting-IP"].ToString();
        return string.IsNullOrEmpty(ip)
            ? contexto.Connection.RemoteIpAddress?.ToString() ?? "desconhecido"
            : ip;
    }
}
