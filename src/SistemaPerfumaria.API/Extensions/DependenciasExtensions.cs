using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.Aplicacao.Interfaces;
using SistemaPerfumaria.Aplicacao.Servicos;
using SistemaPerfumaria.Infraestrutura.Dados;
using SistemaPerfumaria.Infraestrutura.Persistencia;

namespace SistemaPerfumaria.API.Extensions;

public static class DependenciasExtensions
{
    public static IServiceCollection AdicionarPersistencia(
        this IServiceCollection servicos, IConfiguration configuracao)
    {
        var conexao = configuracao.GetConnectionString("ConexaoPadrao")
            ?? throw new InvalidOperationException(
                "A connection string 'ConexaoPadrao' não foi encontrada no appsettings.");

        servicos.AddDbContext<AppDbContext>(opcoes =>
            opcoes.UseMySql(conexao, ServerVersion.AutoDetect(conexao)));

        servicos.AddScoped<IMarcaRepositorio, MarcaRepositorio>();
        servicos.AddScoped<IProdutoRepositorio, ProdutoRepositorio>();

        return servicos;
    }

    public static IServiceCollection AdicionarServicosDaAplicacao(this IServiceCollection servicos)
    {
        servicos.AddScoped<IMarcaServico, MarcaServico>();
        servicos.AddScoped<IProdutoServico, ProdutoServico>();

        return servicos;
    }
}
