using Microsoft.AspNetCore.Identity;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Autenticacao;

/// <summary>
/// Usa o PasswordHasher do framework (PBKDF2 com sal aleatório). Não há criptografia própria.
/// </summary>
public class HashSenhaServico : IHashSenhaServico
{
    private readonly PasswordHasher<Usuario> _hasher = new();

    public string GerarHash(string senha) =>
        _hasher.HashPassword(new Usuario(), senha);

    public bool Verificar(string hash, string senha) =>
        _hasher.VerifyHashedPassword(new Usuario(), hash, senha) != PasswordVerificationResult.Failed;
}
