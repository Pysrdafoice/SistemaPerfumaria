using System.Security.Cryptography;
using System.Text;

namespace SistemaPerfumaria.API.Configuracoes;

/// <summary>Segredos trocados com outros sistemas em um cabeçalho. Vazio deixa fechado o que ele protege.</summary>
public static class Segredo
{
    public const int TamanhoMinimo = 32;

    public static bool Valido(string segredo) => segredo.Length is 0 or >= TamanhoMinimo;

    /// <summary>Compara os resumos, que têm sempre o mesmo tamanho, em tempo constante.</summary>
    public static void Exigir(HttpRequest pedido, string cabecalho, string esperado)
    {
        var confere = esperado.Length > 0 && CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(pedido.Headers[cabecalho].ToString())),
            SHA256.HashData(Encoding.UTF8.GetBytes(esperado)));

        if (!confere)
            throw new UnauthorizedAccessException("Acesso não autorizado.");
    }
}
