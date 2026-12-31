using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class ProdutoConfiguracao : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("produtos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nome)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Descricao)
            .HasMaxLength(500);

        builder.Property(p => p.CodigoCatalogo)
            .HasMaxLength(50);

        builder.Property(p => p.Medida)
            .HasPrecision(10, 3);

        builder.Property(p => p.PrecoCusto)
            .HasPrecision(10, 2);

        builder.Property(p => p.PrecoVenda)
            .HasPrecision(10, 2);

        // Token de concorrência: se duas operações alterarem o estoque ao mesmo tempo,
        // a segunda falha em vez de sobrescrever a primeira (evita vender o mesmo item duas vezes).
        builder.Property(p => p.QuantidadeEstoque)
            .IsRequired()
            .IsConcurrencyToken();

        builder.Property(p => p.QuantidadeDesejadaEstoque)
            .IsRequired();

        builder.Property(p => p.Ativo)
            .IsRequired();

        builder.Property(p => p.CriadoEm)
            .IsRequired();

        builder.HasOne(p => p.Marca)
            .WithMany(m => m.Produtos)
            .HasForeignKey(p => new { p.UsuarioId, p.MarcaId })
            .HasPrincipalKey(m => new { m.UsuarioId, m.Id })
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Categoria)
            .WithMany(c => c.Produtos)
            .HasForeignKey(p => new { p.UsuarioId, p.CategoriaId })
            .HasPrincipalKey(c => new { c.UsuarioId, c.Id })
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
