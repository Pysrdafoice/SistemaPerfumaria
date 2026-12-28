using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class ImagemArquivoConfiguracao : IEntityTypeConfiguration<ImagemArquivo>
{
    public void Configure(EntityTypeBuilder<ImagemArquivo> builder)
    {
        builder.ToTable("imagens");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Tipo).IsRequired();
        builder.Property(i => i.RegistroId).IsRequired();

        builder.Property(i => i.TipoConteudo)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.Dados).IsRequired();
        builder.Property(i => i.AtualizadaEm).IsRequired();

        // Uma imagem por produto e uma por marca.
        builder.HasIndex(i => new { i.Tipo, i.RegistroId }).IsUnique();
    }
}
