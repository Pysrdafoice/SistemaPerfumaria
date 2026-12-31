using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class ParcelaConfiguracao : IEntityTypeConfiguration<Parcela>
{
    public void Configure(EntityTypeBuilder<Parcela> builder)
    {
        builder.ToTable("parcelas");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Numero)
            .IsRequired();

        builder.Property(p => p.Valor)
            .HasPrecision(10, 2);

        // Token de concorrência: dois pagamentos simultâneos na mesma parcela não podem
        // passar juntos do saldo. O segundo falha e precisa ser refeito.
        builder.Property(p => p.ValorPago)
            .HasPrecision(10, 2)
            .IsConcurrencyToken();

        builder.Property(p => p.DataVencimento)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(p => p.Situacao)
            .IsRequired();

        builder.Property(p => p.CriadoEm)
            .IsRequired();

        builder.HasMany(p => p.Pagamentos)
            .WithOne(g => g.Parcela)
            .HasForeignKey(g => new { g.UsuarioId, g.ParcelaId })
            .HasPrincipalKey(p => new { p.UsuarioId, p.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => new { p.UsuarioId, p.VendaId, p.Numero })
            .IsUnique();

        builder.HasIndex(p => new { p.UsuarioId, p.DataVencimento, p.Situacao });
    }
}
