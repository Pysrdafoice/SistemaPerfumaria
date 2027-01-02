namespace SistemaPerfumaria.API.Enumeracoes;

public enum StatusEnvioEmail
{
    /// <summary>Reservado por uma execução, que está falando com o provedor.</summary>
    Enviando = 1,

    /// <summary>O provedor aceitou a mensagem. Não garante que ela chegou.</summary>
    Enviado = 2,

    /// <summary>Com certeza não saiu e o motivo pode passar. Há nova tentativa no mesmo dia.</summary>
    FalhaTemporaria = 3,

    /// <summary>Não saiu e não será tentado de novo.</summary>
    Falhou = 4,

    /// <summary>Não dá para saber se saiu. Não é repetido, para a pessoa não receber duas vezes.</summary>
    Incerto = 5,

    /// <summary>Modo simulado: nada saiu.</summary>
    Simulado = 6,

    /// <summary>Destinatário fora da lista autorizada da homologação.</summary>
    Ignorado = 7,

    /// <summary>O Brevo confirmou a entrega pelo webhook.</summary>
    Entregue = 8
}
