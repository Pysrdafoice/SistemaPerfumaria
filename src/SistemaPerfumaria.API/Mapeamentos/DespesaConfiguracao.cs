using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.Infraestrutura.Mapeamentos;

public class DespesaConfiguracao : IEntityTypeConfiguration<Despesa>
{
    public void Configure(EntityTypeBuilder<Despesa> builder)
    {
        builder.ToTable("despesas");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Descricao)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(d => d.Valor)
            .HasPrecision(10, 2);

        builder.Property(d => d.DataDespesa)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(d => d.Observacao)
            .HasMaxLength(300);

        builder.Property(d => d.CriadoEm)
            .IsRequired();

        builder.HasOne(d => d.Usuario)
            .WithMany()
            .HasForeignKey(d => d.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(d => d.DataDespesa);
    }
}
