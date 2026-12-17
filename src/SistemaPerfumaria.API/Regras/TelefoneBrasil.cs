namespace SistemaPerfumaria.API.Regras;

public static class TelefoneBrasil
{
    public static string? Normalizar(string? telefone)
    {
        if (string.IsNullOrWhiteSpace(telefone))
            return null;

        var digitos = new string(telefone.Where(char.IsDigit).ToArray());
        if (digitos.Length != 11)
            throw new InvalidOperationException("Telefone inválido. Informe o DDD e os 11 dígitos.");

        return digitos;
    }
}
