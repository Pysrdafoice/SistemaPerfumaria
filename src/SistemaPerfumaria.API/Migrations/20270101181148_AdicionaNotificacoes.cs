using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SistemaPerfumaria.API.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaNotificacoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "notificacoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Titulo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Mensagem = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Tipo = table.Column<int>(type: "integer", nullable: false),
                    Prioridade = table.Column<int>(type: "integer", nullable: false),
                    ChaveEvento = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ReferenciaId = table.Column<int>(type: "integer", nullable: true),
                    ModuloOrigem = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Lida = table.Column<bool>(type: "boolean", nullable: false),
                    DataLeitura = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Resolvida = table.Column<bool>(type: "boolean", nullable: false),
                    DataResolucao = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notificacoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_notificacoes_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_notificacoes_UsuarioId_ChaveEvento",
                table: "notificacoes",
                columns: new[] { "UsuarioId", "ChaveEvento" },
                unique: true,
                filter: "NOT \"Resolvida\"");

            migrationBuilder.CreateIndex(
                name: "IX_notificacoes_UsuarioId_CriadoEm",
                table: "notificacoes",
                columns: new[] { "UsuarioId", "CriadoEm" });

            migrationBuilder.CreateIndex(
                name: "IX_notificacoes_UsuarioId_Lida_CriadoEm",
                table: "notificacoes",
                columns: new[] { "UsuarioId", "Lida", "CriadoEm" });

            // Sem políticas, a API REST do Supabase não lê nem grava nada nesta tabela.
            migrationBuilder.Sql("ALTER TABLE notificacoes ENABLE ROW LEVEL SECURITY;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "notificacoes");
        }
    }
}
