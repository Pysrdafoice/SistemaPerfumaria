namespace SistemaPerfumaria.API.Configuracoes;

/// <summary>Endereço público do site (variável de ambiente Frontend__BaseUrl), usado nos links dos e-mails.</summary>
public sealed class FrontendConfiguracao
{
    public string BaseUrl { get; set; } = string.Empty;

    public bool Valida =>
        Uri.TryCreate(BaseUrl, UriKind.Absolute, out var url)
        && (url.Scheme == Uri.UriSchemeHttps || (url.Scheme == Uri.UriSchemeHttp && url.IsLoopback));

    public string Link(string caminho) => $"{BaseUrl.TrimEnd('/')}/{caminho.TrimStart('/')}";
}
