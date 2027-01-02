using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.DadosDeTeste;

/// <summary>
/// "dotnet run -- --dados-de-teste popular|limpar|recriar": mexe nos dados fictícios e sai, sem subir a API.
/// </summary>
public static class DadosDeTesteComando
{
    private const string Opcao = "--dados-de-teste";

    /// <returns>Falso quando o comando não foi pedido e a API deve iniciar normalmente.</returns>
    public static async Task<bool> ExecutarAsync(WebApplication app, string[] args)
    {
        var posicao = Array.IndexOf(args, Opcao);
        if (posicao < 0)
            return false;

        var senha = app.Configuration["DadosDeTeste:Senha"];
        switch (args.ElementAtOrDefault(posicao + 1))
        {
            case "popular":
                await DadosDeTesteSemeador.PopularAsync(app.Services, senha);
                break;
            case "limpar":
                await DadosDeTesteSemeador.LimparAsync(app.Services);
                break;
            case "recriar":
                BancoDoAmbiente.ConferirRecriacao(app.Environment, app.Configuration.GetConnectionString("ConexaoPadrao")!);
                // Antes de apagar: sem a senha, o comando pararia com o banco vazio.
                DadosDeTesteSemeador.ConferirSenha(senha);
                await using (var escopo = app.Services.CreateAsyncScope())
                {
                    var banco = escopo.ServiceProvider.GetRequiredService<AppDbContext>().Database;
                    await banco.EnsureDeletedAsync();
                    await banco.MigrateAsync();
                }
                await DadosDeTesteSemeador.PopularAsync(app.Services, senha);
                break;
            default:
                throw new InvalidOperationException($"Use {Opcao} popular, limpar ou recriar.");
        }

        app.Logger.LogInformation("Dados de teste: concluído");
        return true;
    }
}
