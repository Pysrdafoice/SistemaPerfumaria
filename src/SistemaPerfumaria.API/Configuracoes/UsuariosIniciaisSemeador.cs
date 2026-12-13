using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Entidades;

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
    private const int TamanhoMinimoSenha = 10;

    public static async Task SemearAsync(IServiceProvider provedor, IConfiguration configuracao)
    {
        var iniciais = configuracao
            .GetSection("UsuariosIniciais")
            .Get<List<UsuarioInicialConfiguracao>>();

        if (iniciais is null || iniciais.Count == 0)
            return;

        var usuarios = provedor.GetRequiredService<IUsuarioRepositorio>();
        var hash = provedor.GetRequiredService<IHashSenhaServico>();
        var unidadeDeTrabalho = provedor.GetRequiredService<IUnidadeDeTrabalho>();

        foreach (var item in iniciais)
        {
            if (string.IsNullOrWhiteSpace(item.Nome) ||
                string.IsNullOrWhiteSpace(item.Email) ||
                string.IsNullOrWhiteSpace(item.Senha))
                throw new InvalidOperationException(
                    "Cada item de UsuariosIniciais precisa de Nome, Email e Senha.");

            if (item.Senha.Length < TamanhoMinimoSenha)
                throw new InvalidOperationException(
                    $"A senha de {item.Email} deve ter pelo menos {TamanhoMinimoSenha} caracteres.");

            var nome = item.Nome.Trim();
            var email = item.Email.Trim().ToLowerInvariant();

            if (await usuarios.ObterPorEmailAsync(email) is not null)
                continue;

            if (await usuarios.NomeExisteAsync(nome))
                throw new InvalidOperationException(
                    $"Já existe um usuário cadastrado com o nome '{nome}'.");

            usuarios.Adicionar(new Usuario
            {
                Nome = nome,
                Email = email,
                SenhaHash = hash.GerarHash(item.Senha)
            });

            await unidadeDeTrabalho.SalvarAsync();
        }
    }
}
