namespace SistemaPerfumaria.API.Enumeracoes;

public enum ModoEmail
{
    /// <summary>Nada sai: a mensagem fica só na memória da API. É o padrão.</summary>
    Simulado = 0,

    /// <summary>Envia pelo Brevo, só para os endereços da lista autorizada.</summary>
    Homologacao = 1,

    /// <summary>Envia para qualquer destinatário. Exclusivo de produção.</summary>
    Real = 2
}
