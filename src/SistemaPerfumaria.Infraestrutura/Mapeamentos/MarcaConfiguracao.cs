using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.Dominio.Entidades;

namespace SistemaPerfumaria.Infraestrutura.Mapeamentos;

public class MarcaConfiguracao : IEntityTypeConfiguration<Marca>
{
    public void Configure(EntityTypeBuilder<Marca> builder)
    {
        builder.ToTable("marcas");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Nome)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(m => m.Nome)
            .IsUnique();

        builder.Property(m => m.Ativa)
            .IsRequired();

        builder.Property(m => m.CriadoEm)
            .IsRequired();
    }
}
