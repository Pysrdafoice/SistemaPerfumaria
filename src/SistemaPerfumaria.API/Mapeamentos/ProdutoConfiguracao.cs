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

        builder.Property(p => p.CodigoInterno)
            .HasMaxLength(50);

        builder.HasIndex(p => p.CodigoInterno)
            .IsUnique();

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

        builder.Property(p => p.EstoqueMinimo)
            .IsRequired();

        builder.Property(p => p.QuantidadeDesejadaEstoque)
            .IsRequired();

        builder.Property(p => p.Ativo)
            .IsRequired();

        builder.Property(p => p.CriadoEm)
            .IsRequired();

        builder.HasOne(p => p.Marca)
            .WithMany(m => m.Produtos)
            .HasForeignKey(p => p.MarcaId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Categoria)
            .WithMany(c => c.Produtos)
            .HasForeignKey(p => p.CategoriaId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
