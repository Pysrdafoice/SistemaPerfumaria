using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Configuracoes;

public class UsuarioInicialConfiguracao
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}

/// <summary>
/// Cria as contas administrativas listadas em "UsuariosIniciais" que ainda não existem.
/// </summary>
public static class UsuariosIniciaisSemeador
{
    private const int TamanhoMaximoNome = 100;
    private const int TamanhoMaximoEmail = 150;
    private const int TamanhoMinimoSenha = 10;
    private const int TamanhoMaximoSenha = 200;

    public static async Task SemearAsync(IServiceProvider provedor, IConfiguration configuracao)
    {
        var iniciais = configuracao
            .GetSection("UsuariosIniciais")
            .Get<List<UsuarioInicialConfiguracao>>();

        if (iniciais is null || iniciais.Count == 0)
            return;

        var usuariosValidados = iniciais.Select(Validar).ToList();
        var contexto = provedor.GetRequiredService<AppDbContext>();

        if (!await contexto.Database.CanConnectAsync())
            throw new InvalidOperationException(
                "Não foi possível conectar ao banco de dados para criar os usuários iniciais.");

        var migrationsPendentes = await contexto.Database.GetPendingMigrationsAsync();
        if (migrationsPendentes.Any())
            throw new InvalidOperationException(
                "Existem migrations pendentes. Aplique as migrations antes de criar os usuários iniciais.");

        var usuarios = provedor.GetRequiredService<IUsuarioRepositorio>();
        var hash = provedor.GetRequiredService<IHashSenhaServico>();
        var unidadeDeTrabalho = provedor.GetRequiredService<IUnidadeDeTrabalho>();

        foreach (var item in usuariosValidados)
        {
            if (await usuarios.ObterPorEmailAsync(item.Email) is not null)
                continue;

            if (await usuarios.NomeExisteAsync(item.Nome))
                throw new InvalidOperationException(
                    $"Já existe um usuário cadastrado com o nome '{item.Nome}'.");

            usuarios.Adicionar(new Usuario
            {
                Nome = item.Nome,
                Email = item.Email,
                SenhaHash = hash.GerarHash(item.Senha),
                // Quem cria a conta é o administrador, que responde pelo endereço.
                EmailVerificado = true
            });

            await unidadeDeTrabalho.SalvarAsync();
        }
    }

    private static UsuarioInicialConfiguracao Validar(UsuarioInicialConfiguracao item)
    {
        if (string.IsNullOrWhiteSpace(item.Nome) ||
            string.IsNullOrWhiteSpace(item.Email) ||
            string.IsNullOrWhiteSpace(item.Senha))
            throw new InvalidOperationException(
                "Cada item de UsuariosIniciais precisa de Nome, Email e Senha.");

        var nome = item.Nome.Trim();
        if (nome.Length > TamanhoMaximoNome)
            throw new InvalidOperationException(
                $"O nome do usuário inicial deve ter no máximo {TamanhoMaximoNome} caracteres.");

        var email = item.Email.Trim().ToLowerInvariant();
        if (email.Length > TamanhoMaximoEmail || !new EmailAddressAttribute().IsValid(email))
            throw new InvalidOperationException(
                "O e-mail do usuário inicial é inválido.");

        if (item.Senha.Length < TamanhoMinimoSenha || item.Senha.Length > TamanhoMaximoSenha)
            throw new InvalidOperationException(
                $"A senha de {email} deve ter entre {TamanhoMinimoSenha} e {TamanhoMaximoSenha} caracteres.");

        return new UsuarioInicialConfiguracao
        {
            Nome = nome,
            Email = email,
            Senha = item.Senha
        };
    }
}
