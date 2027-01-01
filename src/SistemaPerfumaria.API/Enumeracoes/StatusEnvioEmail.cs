namespace SistemaPerfumaria.API.Enumeracoes;

public enum StatusEnvioEmail
{
    /// <summary>Reservado por uma execução, que está falando com o provedor.</summary>
    Enviando = 1,
    Enviado = 2,

    /// <summary>Com certeza não saiu e o motivo pode passar. Há nova tentativa no mesmo dia.</summary>
    FalhaTemporaria = 3,

    /// <summary>Não saiu e não será tentado de novo.</summary>
    Falhou = 4,

    /// <summary>Não dá para saber se saiu. Não é repetido, para a pessoa não receber duas vezes.</summary>
    Incerto = 5
}
