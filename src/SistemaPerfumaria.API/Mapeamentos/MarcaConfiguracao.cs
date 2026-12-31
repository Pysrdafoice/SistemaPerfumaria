using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

/// <summary>
/// Só configura o desconto e o nome único por usuário. O restante da marca (tabela, colunas) segue
/// as convenções do EF, como já estava, para não alterar o que existe no banco.
/// </summary>
public class MarcaConfiguracao : IEntityTypeConfiguration<Marca>
{
    public void Configure(EntityTypeBuilder<Marca> builder)
    {
        builder.Property(m => m.PercentualDesconto)
            .HasPrecision(5, 2);

        builder.HasIndex(m => new { m.UsuarioId, m.Nome })
            .IsUnique();
    }
}
