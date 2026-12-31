namespace SistemaPerfumaria.API.Interfaces;

public interface IHashSenhaServico
{
    string GerarHash(string senha);
    /// <summary>Sem hash (conta inexistente) faz a mesma conta e devolve falso, para levar o mesmo tempo.</summary>
    bool Verificar(string? hash, string senha);
}
