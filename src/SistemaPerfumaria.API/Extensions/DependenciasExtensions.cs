using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Autenticacao;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Repositorio;
using SistemaPerfumaria.API.Servicos;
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
                "A connection string 'ConexaoPadrao' não foi configurada.");

        servicos.AddDbContext<AppDbContext>(opcoes =>
            opcoes.UseNpgsql(conexao));

        servicos.AddScoped<IUnidadeDeTrabalho, UnidadeDeTrabalho>();
        servicos.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
        servicos.AddScoped<IRecuperacaoSenhaRepositorio, RecuperacaoSenhaRepositorio>();

        servicos.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
        servicos.AddScoped<IMarcaRepositorio, MarcaRepositorio>();
        servicos.AddScoped<IProdutoRepositorio, ProdutoRepositorio>();
        servicos.AddScoped<IClienteRepositorio, ClienteRepositorio>();
        servicos.AddScoped<IMovimentacaoEstoqueRepositorio, MovimentacaoEstoqueRepositorio>();
        servicos.AddScoped<IRegistroAuditoriaRepositorio, RegistroAuditoriaRepositorio>();
        servicos.AddScoped<IVendaRepositorio, VendaRepositorio>();
        servicos.AddScoped<IParcelaRepositorio, ParcelaRepositorio>();
        servicos.AddScoped<IPagamentoRepositorio, PagamentoRepositorio>();
        servicos.AddScoped<IDespesaRepositorio, DespesaRepositorio>();
        servicos.AddScoped<IPedidoCompraRepositorio, PedidoCompraRepositorio>();
        servicos.AddScoped<IFinanceiroRepositorio, FinanceiroRepositorio>();
        servicos.AddScoped<IAcertoRepositorio, AcertoRepositorio>();
        servicos.AddScoped<IPainelRepositorio, PainelRepositorio>();
        servicos.AddScoped<IImagemRepositorio, ImagemRepositorio>();
        servicos.AddScoped<INotaRepositorio, NotaRepositorio>();
        servicos.AddScoped<IConfiguracaoNegocioRepositorio, ConfiguracaoNegocioRepositorio>();

        return servicos;
    }

    public static IServiceCollection AdicionarServicosDaAplicacao(this IServiceCollection servicos)
    {
        servicos.AddHttpContextAccessor();
        servicos.AddScoped<IUsuarioAtual, UsuarioAtual>();
        servicos.AddScoped<IHashSenhaServico, HashSenhaServico>();
        servicos.AddScoped<IAuthService, AuthService>();
        servicos.AddScoped<IEmailServico, EmailSmtpServico>();

        servicos.AddScoped<IAuditoriaServico, AuditoriaServico>();
        servicos.AddScoped<ICategoriaServico, CategoriaServico>();
        servicos.AddScoped<IMarcaServico, MarcaServico>();
        servicos.AddScoped<IProdutoServico, ProdutoServico>();
        servicos.AddScoped<IClienteServico, ClienteServico>();
        servicos.AddScoped<IEstoqueServico, EstoqueServico>();
        servicos.AddScoped<IVendaServico, VendaServico>();
        servicos.AddScoped<IParcelaServico, ParcelaServico>();
        servicos.AddScoped<IDespesaServico, DespesaServico>();
        servicos.AddScoped<IPedidoCompraServico, PedidoCompraServico>();
        servicos.AddScoped<IFinanceiroServico, FinanceiroServico>();
        servicos.AddScoped<IAcertoServico, AcertoServico>();
        servicos.AddScoped<IPainelServico, PainelServico>();
        servicos.AddScoped<IImagemServico, ImagemServico>();
        servicos.AddScoped<INotaServico, NotaServico>();
        servicos.AddScoped<IConfiguracaoNegocioServico, ConfiguracaoNegocioServico>();

        return servicos;
    }
}
