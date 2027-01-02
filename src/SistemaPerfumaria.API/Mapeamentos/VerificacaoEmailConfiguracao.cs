using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class VerificacaoEmailConfiguracao : IEntityTypeConfiguration<VerificacaoEmail>
{
    public void Configure(EntityTypeBuilder<VerificacaoEmail> builder)
    {
        builder.ToTable("verificacoes_email");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.TokenHash)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(v => v.ExpiraEmUtc).IsRequired();

        // Dois cliques ao mesmo tempo: só o primeiro grava, e o token vale uma vez só.
        builder.Property(v => v.UsadoEm).IsConcurrencyToken();

        builder.HasOne(v => v.Usuario)
            .WithMany()
            .HasForeignKey(v => v.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(v => v.TokenHash);
        builder.HasIndex(v => new { v.UsuarioId, v.CriadoEm });

        // Um pedido pendente por conta: dois reenvios ao mesmo tempo não geram dois links válidos.
        builder.HasIndex(v => v.UsuarioId)
            .IsUnique()
            .HasFilter("\"UsadoEm\" IS NULL AND \"InvalidadoEm\" IS NULL")
            .HasDatabaseName("IX_verificacoes_email_pendente");
    }
}
