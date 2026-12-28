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

    public bool Configurado =>
        !string.IsNullOrWhiteSpace(Host) && !string.IsNullOrWhiteSpace(Remetente);
}
