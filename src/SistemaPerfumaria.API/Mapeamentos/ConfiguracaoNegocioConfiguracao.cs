using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class ConfiguracaoNegocioConfiguracao : IEntityTypeConfiguration<ConfiguracaoNegocio>
{
    public void Configure(EntityTypeBuilder<ConfiguracaoNegocio> builder)
    {
        // Uma configuração por usuário.
        builder.HasIndex(c => c.UsuarioId)
            .IsUnique();
    }
}
