using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class UsuarioConfiguracao : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(usuario => usuario.Id);

        builder.Property(usuario => usuario.Nome)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(usuario => usuario.Nome)
            .IsUnique();

        builder.Property(usuario => usuario.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(usuario => usuario.Email)
            .IsUnique();

        builder.Property(usuario => usuario.SenhaHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(usuario => usuario.Ativo)
            .IsRequired();

        builder.Property(usuario => usuario.AceitouPoliticaEm);

        builder.Property(usuario => usuario.VersaoPoliticaAceita)
            .HasMaxLength(20);

        builder.Property(usuario => usuario.EmailVerificado)
            .IsRequired();

        builder.Property(usuario => usuario.EmailVerificadoEm);

        builder.Property(usuario => usuario.CriadoEm)
            .IsRequired();
    }
}
