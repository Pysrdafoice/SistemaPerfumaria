using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class VendaConfiguracao : IEntityTypeConfiguration<Venda>
{
    public void Configure(EntityTypeBuilder<Venda> builder)
    {
        builder.ToTable("vendas");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.ChaveIdempotencia)
            .IsRequired();

        builder.HasIndex(v => v.ChaveIdempotencia)
            .IsUnique();

        builder.Property(v => v.Tipo)
            .IsRequired();

        builder.Property(v => v.Situacao)
            .IsRequired();

        builder.Property(v => v.ValorTotal)
            .HasPrecision(10, 2);

        builder.Property(v => v.MotivoCancelamento)
            .HasMaxLength(300);

        builder.Property(v => v.CriadoEm)
            .IsRequired();

        builder.HasOne(v => v.Cliente)
            .WithMany()
            .HasForeignKey(v => v.ClienteId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.Usuario)
            .WithMany()
            .HasForeignKey(v => v.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(v => v.Itens)
            .WithOne(i => i.Venda)
            .HasForeignKey(i => i.VendaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(v => v.Parcelas)
            .WithOne(p => p.Venda)
            .HasForeignKey(p => p.VendaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(v => v.CriadoEm);
        builder.HasIndex(v => new { v.ClienteId, v.Situacao });
    }
}
