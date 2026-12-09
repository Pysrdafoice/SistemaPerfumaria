using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class RegistroAuditoriaConfiguracao : IEntityTypeConfiguration<RegistroAuditoria>
{
    public void Configure(EntityTypeBuilder<RegistroAuditoria> builder)
    {
        builder.ToTable("registros_auditoria");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Acao)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(r => r.Entidade)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(r => r.Descricao)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(r => r.CriadoEm)
            .IsRequired();

        builder.HasOne(r => r.Usuario)
            .WithMany()
            .HasForeignKey(r => r.UsuarioId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => new { r.Entidade, r.EntidadeId });
        builder.HasIndex(r => r.CriadoEm);
    }
}
