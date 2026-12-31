using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class NotaConfiguracao : IEntityTypeConfiguration<Nota>
{
    public void Configure(EntityTypeBuilder<Nota> builder)
    {
        builder.HasOne(n => n.Cliente)
            .WithMany()
            .HasForeignKey(n => new { n.UsuarioId, n.ClienteId })
            .HasPrincipalKey(c => new { c.UsuarioId, c.Id })
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
