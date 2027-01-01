using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SistemaPerfumaria.API.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaConfiguracoesNotificacao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "configuracoes_notificacao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NotificarBoletos = table.Column<bool>(type: "boolean", nullable: false),
                    DiasAntecedenciaBoletos = table.Column<int>(type: "integer", nullable: false),
                    NotificarBoletosVencidos = table.Column<bool>(type: "boolean", nullable: false),
                    NotificarContasReceber = table.Column<bool>(type: "boolean", nullable: false),
                    DiasAntecedenciaContasReceber = table.Column<int>(type: "integer", nullable: false),
                    NotificarPagamentosAtrasados = table.Column<bool>(type: "boolean", nullable: false),
                    NotificarEstoqueBaixo = table.Column<bool>(type: "boolean", nullable: false),
                    NotificarProdutosEsgotados = table.Column<bool>(type: "boolean", nullable: false),
                    NotificarAniversarios = table.Column<bool>(type: "boolean", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_configuracoes_notificacao", x => x.Id);
                    table.CheckConstraint("CK_configuracoes_notificacao_DiasAntecedenciaBoletos", "\"DiasAntecedenciaBoletos\" BETWEEN 0 AND 30");
                    table.CheckConstraint("CK_configuracoes_notificacao_DiasAntecedenciaContasReceber", "\"DiasAntecedenciaContasReceber\" BETWEEN 0 AND 30");
                    table.ForeignKey(
                        name: "FK_configuracoes_notificacao_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_configuracoes_notificacao_UsuarioId",
                table: "configuracoes_notificacao",
                column: "UsuarioId",
                unique: true);

            // Sem políticas, a API REST do Supabase não lê nem grava nada nesta tabela.
            migrationBuilder.Sql("ALTER TABLE configuracoes_notificacao ENABLE ROW LEVEL SECURITY;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "configuracoes_notificacao");
        }
    }
}
