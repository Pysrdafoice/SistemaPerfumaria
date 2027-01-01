using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class NotificacaoConfiguracao : IEntityTypeConfiguration<Notificacao>
{
    public const int TamanhoTitulo = 100;
    public const int TamanhoMensagem = 500;
    public const int TamanhoChave = 100;
    public const int TamanhoModulo = 50;

    public void Configure(EntityTypeBuilder<Notificacao> builder)
    {
        builder.ToTable("notificacoes");

        builder.HasKey(n => n.Id);

        builder.Property(n => n.Titulo).IsRequired().HasMaxLength(TamanhoTitulo);
        builder.Property(n => n.Mensagem).IsRequired().HasMaxLength(TamanhoMensagem);
        builder.Property(n => n.Tipo).IsRequired();
        builder.Property(n => n.Prioridade).IsRequired();
        builder.Property(n => n.ChaveEvento).IsRequired().HasMaxLength(TamanhoChave);
        builder.Property(n => n.ModuloOrigem).IsRequired().HasMaxLength(TamanhoModulo);
        builder.Property(n => n.CriadoEm).IsRequired();

        // Token de concorrência: duas execuções simultâneas não resolvem a mesma notificação duas vezes.
        builder.Property(n => n.Resolvida).IsConcurrencyToken();

        // Só as não resolvidas: uma pendência nova pode voltar a avisar depois que a antiga acabou.
        builder.HasIndex(n => new { n.UsuarioId, n.ChaveEvento })
            .IsUnique()
            .HasFilter("NOT \"Resolvida\"");

        builder.HasIndex(n => new { n.UsuarioId, n.CriadoEm });
        builder.HasIndex(n => new { n.UsuarioId, n.Lida, n.CriadoEm });
    }
}
