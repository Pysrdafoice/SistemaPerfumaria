using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SistemaPerfumaria.API.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaMonitoramentoResumo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EntregueEm",
                table: "envios_email",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "execucoes_resumo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Origem = table.Column<int>(type: "integer", nullable: false),
                    DataReferencia = table.Column<DateOnly>(type: "date", nullable: false),
                    InicioEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FimEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Usuarios = table.Column<int>(type: "integer", nullable: false),
                    Enviados = table.Column<int>(type: "integer", nullable: false),
                    Simulados = table.Column<int>(type: "integer", nullable: false),
                    Falhas = table.Column<int>(type: "integer", nullable: false),
                    Ignorados = table.Column<int>(type: "integer", nullable: false),
                    Motivos = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_execucoes_resumo", x => x.Id);
                });

            // Sem políticas, a API REST do Supabase não lê nem grava nada nesta tabela.
            migrationBuilder.Sql("ALTER TABLE execucoes_resumo ENABLE ROW LEVEL SECURITY;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "execucoes_resumo");

            migrationBuilder.DropColumn(
                name: "EntregueEm",
                table: "envios_email");
        }
    }
}
