using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class ConfiguracaoNotificacaoConfiguracao : IEntityTypeConfiguration<ConfiguracaoNotificacao>
{
    public void Configure(EntityTypeBuilder<ConfiguracaoNotificacao> builder)
    {
        builder.ToTable("configuracoes_notificacao", tabela =>
        {
            foreach (var coluna in new[]
            {
                nameof(ConfiguracaoNotificacao.DiasAntecedenciaBoletos),
                nameof(ConfiguracaoNotificacao.DiasAntecedenciaContasReceber)
            })
                tabela.HasCheckConstraint(
                    $"CK_configuracoes_notificacao_{coluna}",
                    $"\"{coluna}\" BETWEEN {ConfiguracaoNotificacao.AntecedenciaMinima} AND {ConfiguracaoNotificacao.AntecedenciaMaxima}");
        });

        // Uma configuração por usuário.
        builder.HasIndex(c => c.UsuarioId)
            .IsUnique();
    }
}
