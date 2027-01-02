using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SistemaPerfumaria.API.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaVerificacaoEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EmailVerificado",
                table: "Usuarios",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "EmailVerificadoEm",
                table: "Usuarios",
                type: "timestamp with time zone",
                nullable: true);

            // Quem já tinha conta continua entrando. EmailVerificadoEm fica nulo: mostra que não houve confirmação.
            migrationBuilder.Sql("UPDATE \"Usuarios\" SET \"EmailVerificado\" = TRUE;");

            migrationBuilder.CreateTable(
                name: "verificacoes_email",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    TokenHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    ExpiraEmUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    InvalidadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_verificacoes_email", x => x.Id);
                    table.ForeignKey(
                        name: "FK_verificacoes_email_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_verificacoes_email_pendente",
                table: "verificacoes_email",
                column: "UsuarioId",
                unique: true,
                filter: "\"UsadoEm\" IS NULL AND \"InvalidadoEm\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_verificacoes_email_TokenHash",
                table: "verificacoes_email",
                column: "TokenHash");

            migrationBuilder.CreateIndex(
                name: "IX_verificacoes_email_UsuarioId_CriadoEm",
                table: "verificacoes_email",
                columns: new[] { "UsuarioId", "CriadoEm" });

            // Sem políticas, a API REST do Supabase não lê nem grava nada nesta tabela.
            migrationBuilder.Sql("ALTER TABLE verificacoes_email ENABLE ROW LEVEL SECURITY;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "verificacoes_email");

            migrationBuilder.DropColumn(
                name: "EmailVerificado",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "EmailVerificadoEm",
                table: "Usuarios");
        }
    }
}
