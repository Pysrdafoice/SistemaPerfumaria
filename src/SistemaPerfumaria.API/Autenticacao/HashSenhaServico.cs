using Microsoft.AspNetCore.Identity;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Autenticacao;

/// <summary>
/// Usa o PasswordHasher do framework (PBKDF2 com sal aleatório). Não há criptografia própria.
/// </summary>
public class HashSenhaServico : IHashSenhaServico
{
    private static readonly string HashDeContaInexistente =
        new PasswordHasher<Usuario>().HashPassword(new Usuario(), Guid.NewGuid().ToString());

    private readonly PasswordHasher<Usuario> _hasher = new();

    public string GerarHash(string senha) =>
        _hasher.HashPassword(new Usuario(), senha);

    public bool Verificar(string? hash, string senha)
    {
        var resultado = _hasher.VerifyHashedPassword(new Usuario(), hash ?? HashDeContaInexistente, senha);
        return hash is not null && resultado != PasswordVerificationResult.Failed;
    }
}
