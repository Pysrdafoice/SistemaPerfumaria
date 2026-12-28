using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class RecuperacaoSenhaConfiguracao : IEntityTypeConfiguration<RecuperacaoSenha>
{
    public void Configure(EntityTypeBuilder<RecuperacaoSenha> builder)
    {
        builder.ToTable("recuperacoes_senha");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.CodigoHash)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(r => r.ExpiraEmUtc).IsRequired();

        builder.HasOne(r => r.Usuario)
            .WithMany()
            .HasForeignKey(r => r.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => new { r.UsuarioId, r.CriadoEm });
    }
}
