using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class PedidoCompraConfiguracao : IEntityTypeConfiguration<PedidoCompra>
{
    public void Configure(EntityTypeBuilder<PedidoCompra> builder)
    {
        builder.ToTable("pedidos_compra");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.DataFaturamento).HasColumnType("date").IsRequired();
        builder.Property(p => p.DataVencimento).HasColumnType("date").IsRequired();
        builder.Property(p => p.DataPagamento).HasColumnType("date");

        builder.Property(p => p.Modalidade).IsRequired();

        // Token de concorrência: dois pagamentos simultâneos do mesmo boleto não passam juntos.
        // O segundo falha e precisa ser refeito.
        builder.Property(p => p.Situacao)
            .IsRequired()
            .IsConcurrencyToken();

        builder.Property(p => p.PercentualDesconto).HasPrecision(5, 2);
        builder.Property(p => p.ValorMulta).HasPrecision(10, 2);
        builder.Property(p => p.ValorJuros).HasPrecision(10, 2);

        builder.Property(p => p.Observacao).HasMaxLength(300);
        builder.Property(p => p.CriadoEm).IsRequired();

        builder.HasOne(p => p.Marca)
            .WithMany()
            .HasForeignKey(p => new { p.UsuarioId, p.MarcaId })
            .HasPrincipalKey(m => new { m.UsuarioId, m.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Despesa)
            .WithMany()
            .HasForeignKey(p => new { p.UsuarioId, p.DespesaId })
            .HasPrincipalKey(d => new { d.UsuarioId, d.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Itens)
            .WithOne(i => i.PedidoCompra)
            .HasForeignKey(i => new { i.UsuarioId, i.PedidoCompraId })
            .HasPrincipalKey(p => new { p.UsuarioId, p.Id })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => new { p.UsuarioId, p.Situacao, p.DataVencimento });
        builder.HasIndex(p => new { p.UsuarioId, p.DataFaturamento });
    }
}

public class ItemPedidoCompraConfiguracao : IEntityTypeConfiguration<ItemPedidoCompra>
{
    public void Configure(EntityTypeBuilder<ItemPedidoCompra> builder)
    {
        builder.ToTable("itens_pedido_compra");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Quantidade).IsRequired();
        builder.Property(i => i.PrecoRevista).HasPrecision(10, 2);
        builder.Property(i => i.CustoUnitario).HasPrecision(10, 2);
        builder.Property(i => i.CriadoEm).IsRequired();

        builder.HasOne(i => i.Produto)
            .WithMany()
            .HasForeignKey(i => new { i.UsuarioId, i.ProdutoId })
            .HasPrincipalKey(p => new { p.UsuarioId, p.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
