using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class EnvioEmailConfiguracao : IEntityTypeConfiguration<EnvioEmail>
{
    public const int TamanhoIdentificador = 200;
    public const int TamanhoErro = 200;

    public void Configure(EntityTypeBuilder<EnvioEmail> builder)
    {
        builder.ToTable("envios_email");

        builder.Property(e => e.IdentificadorProvedor).HasMaxLength(TamanhoIdentificador);
        builder.Property(e => e.Erro).HasMaxLength(TamanhoErro);

        // Token de concorrência: de duas execuções que tentem reenviar, só uma consegue reservar.
        builder.Property(e => e.Status).IsConcurrencyToken();

        // No máximo um resumo por usuário e dia, mesmo com várias instâncias da API.
        builder.HasIndex(e => new { e.UsuarioId, e.Tipo, e.DataReferencia })
            .IsUnique();
    }
}
