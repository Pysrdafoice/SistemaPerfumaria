using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.Dominio.Entidades;

namespace SistemaPerfumaria.Infraestrutura.Mapeamentos;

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

        builder.Property(p => p.PrecoCusto)
            .HasPrecision(10, 2);

        builder.Property(p => p.PrecoVenda)
            .HasPrecision(10, 2);

        builder.Property(p => p.QuantidadeEstoque)
            .IsRequired();

        builder.Property(p => p.EstoqueMinimo)
            .IsRequired();

        builder.Property(p => p.Ativo)
            .IsRequired();

        builder.Property(p => p.CriadoEm)
            .IsRequired();

        builder.HasOne(p => p.Marca)
            .WithMany(m => m.Produtos)
            .HasForeignKey(p => p.MarcaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
