using System.Net.Mail;
using SistemaPerfumaria.API.Enumeracoes;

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

    /// <summary>Sem configuração nada sai. Só o appsettings.Production.json usa o modo Real.</summary>
    public ModoEmail Modo { get; set; } = ModoEmail.Simulado;

    /// <summary>Modo Homologacao: únicos endereços que recebem (Email__DestinatariosAutorizados__0, __1...).</summary>
    public string[] DestinatariosAutorizados { get; set; } = [];

    /// <summary>Modo Simulado: como terminam os envios. Use FalhaTemporaria, Falhou ou Incerto para testar falhas.</summary>
    public StatusEnvioEmail ResultadoSimulado { get; set; } = StatusEnvioEmail.Simulado;

    /// <summary>Segredo do webhook de entrega do Brevo. Vazio deixa o endpoint fechado.</summary>
    public string SegredoWebhook { get; set; } = string.Empty;

    /// <summary>Pronto para mensagens em HTML, que só saem pelo Brevo ou pela simulação.</summary>
    public bool PodeEnviarHtml => Modo == ModoEmail.Simulado || (UsaBrevo && Configurado);

    /// <summary>Recusa combinações que mandariam e-mail a pessoas reais em teste ou deixariam produção sem enviar.</summary>
    public void Validar(IHostEnvironment ambiente)
    {
        if (ambiente.IsProduction() != (Modo == ModoEmail.Real))
            throw new InvalidOperationException(
                $"Email:Modo '{Modo}' não é permitido em {ambiente.EnvironmentName}. Produção usa Real, e só ela.");

        if (!Segredo.Valido(SegredoWebhook))
            throw new InvalidOperationException(
                $"Email:SegredoWebhook deve ter pelo menos {Segredo.TamanhoMinimo} caracteres.");

        if (ResultadoSimulado is not (StatusEnvioEmail.Simulado or StatusEnvioEmail.FalhaTemporaria
            or StatusEnvioEmail.Falhou or StatusEnvioEmail.Incerto))
            throw new InvalidOperationException(
                "Email:ResultadoSimulado deve ser Simulado, FalhaTemporaria, Falhou ou Incerto.");

        if (Modo != ModoEmail.Homologacao)
            return;

        if (ambiente.IsEnvironment(Ambientes.Testing))
            throw new InvalidOperationException("O ambiente Testing nunca envia e-mails reais.");

        if (!UsaBrevo || !Configurado)
            throw new InvalidOperationException("O modo Homologacao exige Email:ChaveApiBrevo e Email:Remetente.");

        if (DestinatariosAutorizados.Length == 0 || !DestinatariosAutorizados.All(EnderecoCompleto))
            throw new InvalidOperationException(
                "O modo Homologacao exige Email:DestinatariosAutorizados com endereços completos, sem curingas.");
    }

    private static bool EnderecoCompleto(string endereco) =>
        !endereco.Contains('*') && MailAddress.TryCreate(endereco, out var lido) && lido.Address == endereco;

    public bool UsaBrevo => !string.IsNullOrWhiteSpace(ChaveApiBrevo);

    public bool Configurado =>
        !string.IsNullOrWhiteSpace(Remetente) && (UsaBrevo || !string.IsNullOrWhiteSpace(Host));
}
