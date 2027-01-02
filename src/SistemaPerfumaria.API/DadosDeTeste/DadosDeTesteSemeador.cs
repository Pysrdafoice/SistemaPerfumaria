using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Regras;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.DadosDeTeste;

/// <summary>
/// Contas fictícias para Development, Testing e Staging. Todas usam um domínio reservado (.test), que não existe na
/// internet, e é por ele que a limpeza as reconhece: contas de outros endereços nunca são alteradas.
/// </summary>
public static class DadosDeTesteSemeador
{
    public const string Dominio = "@homologacao.test";
    private const int TamanhoMinimoSenha = 10;

    /// <param name="Pendencias">Falso cria só o que não gera aviso.</param>
    private record Conta(string Nome, bool Verificada, bool Pendencias, ConfiguracaoNotificacao? Preferencias = null);

    private static Conta[] Contas() =>
    [
        new("verificada", Verificada: true, Pendencias: true),
        new("notificacoes-ligadas", Verificada: true, Pendencias: true, new ConfiguracaoNotificacao()),
        new("nao-verificada", Verificada: false, Pendencias: true),
        new("notificacoes-desligadas", Verificada: true, Pendencias: true, new ConfiguracaoNotificacao
        {
            NotificarBoletos = false, NotificarBoletosVencidos = false, NotificarContasReceber = false,
            NotificarPagamentosAtrasados = false, NotificarEstoqueBaixo = false, NotificarProdutosEsgotados = false,
            NotificarAniversarios = false, ReceberResumoEmail = false
        }),
        new("sem-pendencias", Verificada: true, Pendencias: false)
    ];

    public static void ConferirSenha(string? senha)
    {
        if (senha is null || senha.Length < TamanhoMinimoSenha)
            throw new InvalidOperationException(
                $"Defina DadosDeTeste:Senha com pelo menos {TamanhoMinimoSenha} caracteres para as contas fictícias.");
    }

    /// <summary>Recria as contas fictícias com datas relativas a hoje. Rodar de novo atualiza as datas.</summary>
    public static async Task PopularAsync(IServiceProvider servicos, string? senha)
    {
        ConferirSenha(senha);
        await LimparAsync(servicos);

        var hoje = HorarioBrasil.Hoje(DateTime.UtcNow);
        var numero = 0;
        foreach (var conta in Contas())
        {
            await using var escopo = servicos.CreateAsyncScope();
            var contexto = escopo.ServiceProvider.GetRequiredService<AppDbContext>();
            var usuario = new Usuario
            {
                Nome = $"Teste {conta.Nome}",
                Email = conta.Nome + Dominio,
                SenhaHash = escopo.ServiceProvider.GetRequiredService<IHashSenhaServico>().GerarHash(senha!),
                EmailVerificado = conta.Verificada,
                AceitouPoliticaEm = DateTime.UtcNow,
                VersaoPoliticaAceita = PoliticaPrivacidade.VersaoAtual
            };
            contexto.Usuarios.Add(usuario);
            await contexto.SaveChangesAsync();

            // Daqui em diante valem as mesmas regras de isolamento da API.
            escopo.ServiceProvider.GetRequiredService<UsuarioAtual>().AssumirSemRequisicao(usuario.Id);
            if (conta.Preferencias is { } preferencias)
            {
                preferencias.AtualizadoEm = DateTime.UtcNow;
                contexto.Add(preferencias);
            }
            contexto.AddRange(Registros($"Conta-{++numero}", hoje, conta.Pendencias));
            await contexto.SaveChangesAsync();
        }
    }

    private static IEnumerable<object> Registros(string conta, DateOnly hoje, bool pendencias)
    {
        var categoria = new Categoria { Nome = $"Perfumes {conta}" };
        var normal = Item("Normal", 20);
        yield return normal;

        yield return Venda("Em Dia", hoje.AddDays(-10), paga: true);
        yield return Boleto("pago", hoje.AddDays(-10), pago: true);
        if (!pendencias)
            yield break;

        yield return Item("Baixo", Produto.EstoqueMinimo);
        yield return new Produto { Nome = $"Perfume Sem Estoque {conta}", Categoria = categoria, PrecoCusto = 50, PrecoVenda = 90 };
        yield return Venda("Próximo", hoje.AddDays(2));
        yield return Venda("Vencido", hoje.AddDays(-5));
        yield return Boleto("a vencer", hoje.AddDays(2));
        yield return Boleto("vencido", hoje.AddDays(-5));
        // 1992 é bissexto: aceita também o dia 29/02.
        var aniversariante = Pessoa("Aniversariante");
        aniversariante.DataNascimento = new DateOnly(1992, hoje.Month, hoje.Day);
        yield return aniversariante;

        Produto Item(string estoque, int quantidade) => new()
        {
            Nome = $"Perfume Estoque {estoque} {conta}", Categoria = categoria,
            PrecoCusto = 50, PrecoVenda = 90, QuantidadeEstoque = quantidade
        };

        Cliente Pessoa(string situacao) => new() { Nome = $"Cliente {situacao} {conta}", Telefone = "11900000000" };

        Venda Venda(string situacao, DateOnly vencimento, bool paga = false)
        {
            var parcela = new Parcela { Numero = 1, Valor = 90, DataVencimento = vencimento };
            if (paga)
            {
                parcela.RegistrarPagamento(90);
                parcela.Pagamentos.Add(new Pagamento { Valor = 90, Forma = FormaPagamento.Pix, DataPagamento = vencimento });
            }
            var venda = new Venda
            {
                ChaveIdempotencia = Guid.NewGuid(), Cliente = Pessoa(situacao), Tipo = TipoVenda.Fiado, ValorTotal = 90,
                Itens = [new ItemVenda { Produto = normal, Quantidade = 1, PrecoUnitario = 90, CustoUnitario = 50 }],
                Parcelas = [parcela]
            };
            venda.AtualizarSituacao();
            return venda;
        }

        PedidoCompra Boleto(string situacao, DateOnly vencimento, bool pago = false) => new()
        {
            Marca = new Marca { Nome = $"Marca Boleto {situacao} {conta}", PercentualDesconto = 30, PrazoPagamentoDias = 21 },
            Modalidade = ModalidadePagamentoCompra.PosPago, PercentualDesconto = 30,
            DataFaturamento = vencimento.AddDays(-21), DataVencimento = vencimento,
            Situacao = pago ? SituacaoPedidoCompra.Pago : SituacaoPedidoCompra.AguardandoPagamento,
            DataPagamento = pago ? vencimento : null,
            Despesa = pago ? new Despesa { Descricao = $"Boleto pago {conta}", Valor = 70, DataDespesa = vencimento } : null,
            Itens = [new ItemPedidoCompra { Produto = normal, Quantidade = 1, PrecoRevista = 100, CustoUnitario = 70 }]
        };
    }

    /// <summary>Apaga as contas fictícias e tudo o que é delas. Devolve quantas contas foram apagadas.</summary>
    public static async Task<int> LimparAsync(IServiceProvider servicos)
    {
        if (!servicos.GetRequiredService<IHostEnvironment>().PermiteFerramentasDeTeste())
            throw new InvalidOperationException("Os dados de teste não podem ser usados neste ambiente.");

        await using var escopo = servicos.CreateAsyncScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<AppDbContext>();
        await using var transacao = await contexto.Database.BeginTransactionAsync();

        var ids = await contexto.Usuarios.Where(u => u.Email.EndsWith(Dominio)).Select(u => u.Id).ToListAsync();
        foreach (var tabela in TabelasDasContas(contexto.Model))
        {
            var comando = $"DELETE FROM \"{tabela}\" WHERE \"UsuarioId\" = ANY ({{0}})";
            await contexto.Database.ExecuteSqlRawAsync(comando, ids);
        }
        var apagadas = await contexto.Usuarios.Where(u => ids.Contains(u.Id)).ExecuteDeleteAsync();

        await transacao.CommitAsync();
        return apagadas;
    }

    /// <summary>Todas as tabelas com UsuarioId, as que apontam para outras primeiro. Inclui as que forem criadas depois.</summary>
    private static IEnumerable<string> TabelasDasContas(IModel modelo)
    {
        var restantes = modelo.GetEntityTypes().Where(t => t.FindProperty("UsuarioId") is not null).ToList();
        while (restantes.Count > 0)
        {
            var livre = restantes.First(t => !restantes.Any(
                outra => outra != t && outra.GetForeignKeys().Any(fk => fk.PrincipalEntityType == t)));
            restantes.Remove(livre);
            yield return livre.GetTableName()!;
        }
    }
}
