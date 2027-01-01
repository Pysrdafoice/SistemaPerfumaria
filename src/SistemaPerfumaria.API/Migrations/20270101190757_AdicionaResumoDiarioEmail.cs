using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SistemaPerfumaria.API.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaResumoDiarioEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Quem já tem preferências gravadas começa recebendo, como quem ainda não tem.
            migrationBuilder.AddColumn<bool>(
                name: "ReceberResumoEmail",
                table: "configuracoes_notificacao",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateTable(
                name: "envios_email",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Tipo = table.Column<int>(type: "integer", nullable: false),
                    DataReferencia = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Tentativas = table.Column<int>(type: "integer", nullable: false),
                    UltimaTentativaEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ProximaTentativaEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EnviadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IdentificadorProvedor = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Erro = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_envios_email", x => x.Id);
                    table.ForeignKey(
                        name: "FK_envios_email_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_envios_email_UsuarioId_Tipo_DataReferencia",
                table: "envios_email",
                columns: new[] { "UsuarioId", "Tipo", "DataReferencia" },
                unique: true);

            // Sem políticas, a API REST do Supabase não lê nem grava nada nesta tabela.
            migrationBuilder.Sql("ALTER TABLE envios_email ENABLE ROW LEVEL SECURITY;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "envios_email");

            migrationBuilder.DropColumn(
                name: "ReceberResumoEmail",
                table: "configuracoes_notificacao");
        }
    }
}
