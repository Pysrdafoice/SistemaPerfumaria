using System.Reflection;
using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.Infraestrutura.Dados;

public class AppDbContext : DbContext
{
    private readonly IUsuarioAtual _usuarioAtual;

    public AppDbContext(DbContextOptions<AppDbContext> options, IUsuarioAtual usuarioAtual) : base(options)
    {
        _usuarioAtual = usuarioAtual;
    }

    // Lido a cada consulta pelos filtros globais. Nulo (sem login) não devolve nenhum registro.
    private int? UsuarioAtualId => _usuarioAtual.Id;

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Marca> Marcas => Set<Marca>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<MovimentacaoEstoque> MovimentacoesEstoque => Set<MovimentacaoEstoque>();
    public DbSet<RegistroAuditoria> RegistrosAuditoria => Set<RegistroAuditoria>();
    public DbSet<Venda> Vendas => Set<Venda>();
    public DbSet<ItemVenda> ItensVenda => Set<ItemVenda>();
    public DbSet<Parcela> Parcelas => Set<Parcela>();
    public DbSet<Pagamento> Pagamentos => Set<Pagamento>();
    public DbSet<Despesa> Despesas => Set<Despesa>();
    public DbSet<PedidoCompra> PedidosCompra => Set<PedidoCompra>();
    public DbSet<ItemPedidoCompra> ItensPedidoCompra => Set<ItemPedidoCompra>();
    public DbSet<ImagemArquivo> Imagens => Set<ImagemArquivo>();
    public DbSet<Nota> Notas => Set<Nota>();
    public DbSet<ConfiguracaoNegocio> ConfiguracoesNegocio => Set<ConfiguracaoNegocio>();
    public DbSet<Notificacao> Notificacoes => Set<Notificacao>();
    public DbSet<ConfiguracaoNotificacao> ConfiguracoesNotificacao => Set<ConfiguracaoNotificacao>();
    public DbSet<EnvioEmail> EnviosEmail => Set<EnvioEmail>();
    public DbSet<ExecucaoResumo> ExecucoesResumo => Set<ExecucaoResumo>();
    public DbSet<RecuperacaoSenha> RecuperacoesSenha => Set<RecuperacaoSenha>();
    public DbSet<VerificacaoEmail> VerificacoesEmail => Set<VerificacaoEmail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Toda entidade de usuário recebe o vínculo com o dono e o filtro, inclusive as que forem criadas depois.
        var configurar = typeof(AppDbContext).GetMethod(
            nameof(ConfigurarEntidadeDeUsuario), BindingFlags.Instance | BindingFlags.NonPublic)!;

        foreach (var tipo in modelBuilder.Model.GetEntityTypes()
            .Select(t => t.ClrType)
            .Where(t => typeof(EntidadeDeUsuarioBase).IsAssignableFrom(t))
            .ToList())
            configurar.MakeGenericMethod(tipo).Invoke(this, new object[] { modelBuilder });

        // Na auditoria o usuário é opcional: registro sem usuário não aparece para ninguém na API.
        modelBuilder.Entity<RegistroAuditoria>()
            .HasQueryFilter(r => UsuarioAtualId != null && r.UsuarioId == UsuarioAtualId);

        // Usuario, RecuperacaoSenha e VerificacaoEmail ficam sem filtro de propósito: são usados nas rotas sem login.
        // Os repositórios exigem sempre o usuário encontrado pelo e-mail ou, na confirmação, o hash do token.
        // ExecucaoResumo não é de nenhuma conta: só tem totais.

        base.OnModelCreating(modelBuilder);
    }

    private void ConfigurarEntidadeDeUsuario<T>(ModelBuilder modelBuilder) where T : EntidadeDeUsuarioBase
    {
        var entidade = modelBuilder.Entity<T>();

        entidade.HasOne(e => e.Usuario)
            .WithMany()
            .HasForeignKey(e => e.UsuarioId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // Como token de concorrência, o dono entra no WHERE de todo UPDATE e DELETE: mesmo um registro
        // anexado sem consulta não alcança a linha de outra pessoa.
        entidade.Property(e => e.UsuarioId)
            .IsConcurrencyToken();

        entidade.HasQueryFilter(e => e.UsuarioId == UsuarioAtualId);
    }

    // Os outros SaveChanges do EF passam por estes dois.
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        PreencherEConferirDono();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        PreencherEConferirDono();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void PreencherEConferirDono()
    {
        var entradas = ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToList();

        // Primeiro todos os donos, depois a conferência: um registro novo repassa o dono aos seus itens.
        if (UsuarioAtualId is int dono)
            foreach (var entrada in entradas)
                if (entrada is { State: EntityState.Added, Entity: EntidadeDeUsuarioBase { UsuarioId: 0 } })
                    entrada.Property(nameof(EntidadeDeUsuarioBase.UsuarioId)).CurrentValue = dono;

        foreach (var entrada in entradas)
        {
            if (entrada.Entity is EntidadeDeUsuarioBase registro)
            {
                var usuarioId = UsuarioAtualId
                    ?? throw new UnauthorizedAccessException("Usuário não identificado.");
                var propriedade = entrada.Property(nameof(EntidadeDeUsuarioBase.UsuarioId));

                if (registro.UsuarioId != usuarioId
                    || (entrada.State != EntityState.Added && !usuarioId.Equals(propriedade.OriginalValue)))
                    throw new InvalidOperationException("O registro não pertence ao usuário autenticado.");
            }
            else if (entrada.Entity is RegistroAuditoria auditoria && UsuarioAtualId is int autor)
            {
                auditoria.UsuarioId ??= autor;

                if (auditoria.UsuarioId != autor)
                    throw new InvalidOperationException("O registro não pertence ao usuário autenticado.");
            }
        }
    }
}
