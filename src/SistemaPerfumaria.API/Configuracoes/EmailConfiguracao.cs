namespace SistemaPerfumaria.API.Configuracoes;

/// <summary>
/// Dados do servidor SMTP usado para enviar e-mails (seção "Email" do appsettings ou variáveis de ambiente:
/// Email__Host, Email__Porta, Email__Usuario, Email__Senha, Email__Remetente).
/// </summary>
public sealed class EmailConfiguracao
{
    public string Host { get; set; } = string.Empty;
    public int Porta { get; set; } = 587;
    public string Usuario { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;

    /// <summary>Endereço que aparece como remetente (ex.: nao-responda@seudominio.com.br).</summary>
    public string Remetente { get; set; } = string.Empty;
    public string NomeRemetente { get; set; } = "Minha Perfumaria";
    public bool UsarSsl { get; set; } = true;

    /// <summary>Chave da API do Brevo (Email__ChaveApiBrevo). Se preenchida, o envio usa HTTPS em vez de SMTP.</summary>
    public string ChaveApiBrevo { get; set; } = string.Empty;

    public bool UsaBrevo => !string.IsNullOrWhiteSpace(ChaveApiBrevo);

    public bool Configurado =>
        !string.IsNullOrWhiteSpace(Remetente) && (UsaBrevo || !string.IsNullOrWhiteSpace(Host));
}
