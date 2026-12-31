using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class ItemVendaConfiguracao : IEntityTypeConfiguration<ItemVenda>
{
    public void Configure(EntityTypeBuilder<ItemVenda> builder)
    {
        builder.ToTable("itens_venda");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Quantidade)
            .IsRequired();

        builder.Property(i => i.PrecoUnitario)
            .HasPrecision(10, 2);

        builder.Property(i => i.CustoUnitario)
            .HasPrecision(10, 2);

        builder.Property(i => i.CriadoEm)
            .IsRequired();

        builder.HasOne(i => i.Produto)
            .WithMany()
            .HasForeignKey(i => new { i.UsuarioId, i.ProdutoId })
            .HasPrincipalKey(p => new { p.UsuarioId, p.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
