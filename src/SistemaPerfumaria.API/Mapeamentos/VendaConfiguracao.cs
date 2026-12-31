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

        builder.HasIndex(v => new { v.UsuarioId, v.ChaveIdempotencia })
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
            .HasForeignKey(v => new { v.UsuarioId, v.ClienteId })
            .HasPrincipalKey(c => new { c.UsuarioId, c.Id })
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(v => v.Itens)
            .WithOne(i => i.Venda)
            .HasForeignKey(i => new { i.UsuarioId, i.VendaId })
            .HasPrincipalKey(v => new { v.UsuarioId, v.Id })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(v => v.Parcelas)
            .WithOne(p => p.Venda)
            .HasForeignKey(p => new { p.UsuarioId, p.VendaId })
            .HasPrincipalKey(v => new { v.UsuarioId, v.Id })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(v => new { v.UsuarioId, v.CriadoEm });
        builder.HasIndex(v => new { v.UsuarioId, v.ClienteId, v.Situacao });
    }
}
