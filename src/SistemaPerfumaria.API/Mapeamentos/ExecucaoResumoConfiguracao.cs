using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Mapeamentos;

public class ExecucaoResumoConfiguracao : IEntityTypeConfiguration<ExecucaoResumo>
{
    public const int TamanhoMotivos = 500;

    public void Configure(EntityTypeBuilder<ExecucaoResumo> builder)
    {
        builder.ToTable("execucoes_resumo");
        builder.Property(e => e.Motivos).HasMaxLength(TamanhoMotivos);
    }
}
