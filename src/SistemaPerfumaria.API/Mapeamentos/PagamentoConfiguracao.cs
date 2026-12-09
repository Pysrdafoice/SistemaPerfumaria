using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class PagamentoConfiguracao : IEntityTypeConfiguration<Pagamento>
{
    public void Configure(EntityTypeBuilder<Pagamento> builder)
    {
        builder.ToTable("pagamentos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Valor)
            .HasPrecision(10, 2);

        builder.Property(p => p.Forma)
            .IsRequired();

        builder.Property(p => p.DataPagamento)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(p => p.CriadoEm)
            .IsRequired();

        // Várias chaves nulas são permitidas (pagamentos gerados pela venda à vista).
        builder.HasIndex(p => p.ChaveIdempotencia)
            .IsUnique();

        builder.HasOne(p => p.Usuario)
            .WithMany()
            .HasForeignKey(p => p.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.DataPagamento);
    }
}
