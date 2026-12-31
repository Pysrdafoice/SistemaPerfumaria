using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class ImagemArquivoConfiguracao : IEntityTypeConfiguration<ImagemArquivo>
{
    public void Configure(EntityTypeBuilder<ImagemArquivo> builder)
    {
        // Cada foto é de um produto ou de uma marca, nunca dos dois nem de nenhum.
        builder.ToTable("imagens", tabela => tabela.HasCheckConstraint(
            "CK_imagens_dono",
            "(\"Tipo\" = 1 AND \"ProdutoId\" IS NOT NULL AND \"MarcaId\" IS NULL) OR " +
            "(\"Tipo\" = 2 AND \"MarcaId\" IS NOT NULL AND \"ProdutoId\" IS NULL)"));

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Tipo).IsRequired();
        builder.Property(i => i.TipoConteudo)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.Dados).IsRequired();
        builder.Property(i => i.AtualizadaEm).IsRequired();

        builder.HasOne<Produto>()
            .WithMany()
            .HasForeignKey(i => new { i.UsuarioId, i.ProdutoId })
            .HasPrincipalKey(p => new { p.UsuarioId, p.Id })
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Marca>()
            .WithMany()
            .HasForeignKey(i => new { i.UsuarioId, i.MarcaId })
            .HasPrincipalKey(m => new { m.UsuarioId, m.Id })
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        // Uma imagem por produto e uma por marca.
        builder.HasIndex(i => new { i.UsuarioId, i.ProdutoId }).IsUnique();
        builder.HasIndex(i => new { i.UsuarioId, i.MarcaId }).IsUnique();
    }
}
