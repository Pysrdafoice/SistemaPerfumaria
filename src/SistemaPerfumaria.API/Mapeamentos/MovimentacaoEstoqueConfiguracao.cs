using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class MovimentacaoEstoqueConfiguracao : IEntityTypeConfiguration<MovimentacaoEstoque>
{
    public void Configure(EntityTypeBuilder<MovimentacaoEstoque> builder)
    {
        builder.ToTable("movimentacoes_estoque");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Tipo)
            .IsRequired();

        builder.Property(m => m.Quantidade)
            .IsRequired();

        builder.Property(m => m.QuantidadeAnterior)
            .IsRequired();

        builder.Property(m => m.QuantidadePosterior)
            .IsRequired();

        builder.Property(m => m.Observacao)
            .HasMaxLength(300);

        builder.Property(m => m.CriadoEm)
            .IsRequired();

        builder.HasOne(m => m.Produto)
            .WithMany()
            .HasForeignKey(m => new { m.UsuarioId, m.ProdutoId })
            .HasPrincipalKey(p => new { p.UsuarioId, p.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Venda)
            .WithMany()
            .HasForeignKey(m => new { m.UsuarioId, m.VendaId })
            .HasPrincipalKey(v => new { v.UsuarioId, v.Id })
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => new { m.UsuarioId, m.ProdutoId, m.CriadoEm });
    }
}
