using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Servicos;
using SistemaPerfumaria.API.Dados;
using SistemaPerfumaria.API.Repositorio;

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

        servicos.AddScoped<IUnidadeDeTrabalho, UnidadeDeTrabalho>();

        servicos.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
        servicos.AddScoped<IMarcaRepositorio, MarcaRepositorio>();
        servicos.AddScoped<IProdutoRepositorio, ProdutoRepositorio>();
        servicos.AddScoped<IClienteRepositorio, ClienteRepositorio>();
        servicos.AddScoped<IMovimentacaoEstoqueRepositorio, MovimentacaoEstoqueRepositorio>();
        servicos.AddScoped<IRegistroAuditoriaRepositorio, RegistroAuditoriaRepositorio>();
        servicos.AddScoped<IVendaRepositorio, VendaRepositorio>();
        servicos.AddScoped<IParcelaRepositorio, ParcelaRepositorio>();
        servicos.AddScoped<IPagamentoRepositorio, PagamentoRepositorio>();

        return servicos;
    }

    public static IServiceCollection AdicionarServicosDaAplicacao(this IServiceCollection servicos)
    {
        servicos.AddHttpContextAccessor();
        servicos.AddScoped<IUsuarioAtual, UsuarioAtual>();

        servicos.AddScoped<IAuditoriaServico, AuditoriaServico>();
        servicos.AddScoped<ICategoriaServico, CategoriaServico>();
        servicos.AddScoped<IMarcaServico, MarcaServico>();
        servicos.AddScoped<IProdutoServico, ProdutoServico>();
        servicos.AddScoped<IClienteServico, ClienteServico>();
        servicos.AddScoped<IEstoqueServico, EstoqueServico>();
        servicos.AddScoped<IVendaServico, VendaServico>();
        servicos.AddScoped<IParcelaServico, ParcelaServico>();

        return servicos;
    }
}
