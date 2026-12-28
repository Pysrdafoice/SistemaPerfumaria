using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SistemaPerfumaria.API.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaComprasImagensRecuperacaoSenha : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EstoqueMinimo",
                table: "produtos");

            migrationBuilder.AddColumn<DateTime>(
                name: "AceitouPoliticaEm",
                table: "Usuarios",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VersaoPoliticaAceita",
                table: "Usuarios",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ImagemAtualizadaEm",
                table: "produtos",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ImagemAtualizadaEm",
                table: "Marcas",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PedidoMinimoPontos",
                table: "Marcas",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PercentualDesconto",
                table: "Marcas",
                type: "numeric(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PrazoPagamentoDias",
                table: "Marcas",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "DataNascimento",
                table: "clientes",
                type: "date",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "imagens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Tipo = table.Column<int>(type: "integer", nullable: false),
                    RegistroId = table.Column<int>(type: "integer", nullable: false),
                    TipoConteudo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Dados = table.Column<byte[]>(type: "bytea", nullable: false),
                    AtualizadaEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_imagens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "pedidos_compra",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MarcaId = table.Column<int>(type: "integer", nullable: false),
                    DataFaturamento = table.Column<DateOnly>(type: "date", nullable: false),
                    Modalidade = table.Column<int>(type: "integer", nullable: false),
                    PercentualDesconto = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    Pontos = table.Column<int>(type: "integer", nullable: true),
                    DataVencimento = table.Column<DateOnly>(type: "date", nullable: false),
                    Situacao = table.Column<int>(type: "integer", nullable: false),
                    DataPagamento = table.Column<DateOnly>(type: "date", nullable: true),
                    ValorMulta = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    ValorJuros = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    Observacao = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    DespesaId = table.Column<int>(type: "integer", nullable: true),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pedidos_compra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_pedidos_compra_Marcas_MarcaId",
                        column: x => x.MarcaId,
                        principalTable: "Marcas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pedidos_compra_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pedidos_compra_despesas_DespesaId",
                        column: x => x.DespesaId,
                        principalTable: "despesas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "recuperacoes_senha",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    CodigoHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    ExpiraEmUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Tentativas = table.Column<int>(type: "integer", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recuperacoes_senha", x => x.Id);
                    table.ForeignKey(
                        name: "FK_recuperacoes_senha_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "itens_pedido_compra",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PedidoCompraId = table.Column<int>(type: "integer", nullable: false),
                    ProdutoId = table.Column<int>(type: "integer", nullable: false),
                    Quantidade = table.Column<int>(type: "integer", nullable: false),
                    PrecoRevista = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    CustoUnitario = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_itens_pedido_compra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_itens_pedido_compra_pedidos_compra_PedidoCompraId",
                        column: x => x.PedidoCompraId,
                        principalTable: "pedidos_compra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_itens_pedido_compra_produtos_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "produtos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_imagens_Tipo_RegistroId",
                table: "imagens",
                columns: new[] { "Tipo", "RegistroId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_itens_pedido_compra_PedidoCompraId",
                table: "itens_pedido_compra",
                column: "PedidoCompraId");

            migrationBuilder.CreateIndex(
                name: "IX_itens_pedido_compra_ProdutoId",
                table: "itens_pedido_compra",
                column: "ProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_compra_DataFaturamento",
                table: "pedidos_compra",
                column: "DataFaturamento");

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_compra_DespesaId",
                table: "pedidos_compra",
                column: "DespesaId");

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_compra_MarcaId",
                table: "pedidos_compra",
                column: "MarcaId");

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_compra_Situacao_DataVencimento",
                table: "pedidos_compra",
                columns: new[] { "Situacao", "DataVencimento" });

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_compra_UsuarioId",
                table: "pedidos_compra",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_recuperacoes_senha_UsuarioId_CriadoEm",
                table: "recuperacoes_senha",
                columns: new[] { "UsuarioId", "CriadoEm" });

            // Mesma proteção da migration inicial: sem políticas, a API pública do Supabase não lê nada.
            foreach (var tabela in TabelasNovas)
                migrationBuilder.Sql($"ALTER TABLE \"{tabela}\" ENABLE ROW LEVEL SECURITY;");
        }

        private static readonly string[] TabelasNovas =
        {
            "imagens", "pedidos_compra", "itens_pedido_compra", "recuperacoes_senha"
        };

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "imagens");

            migrationBuilder.DropTable(
                name: "itens_pedido_compra");

            migrationBuilder.DropTable(
                name: "recuperacoes_senha");

            migrationBuilder.DropTable(
                name: "pedidos_compra");

            migrationBuilder.DropColumn(
                name: "AceitouPoliticaEm",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "VersaoPoliticaAceita",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "ImagemAtualizadaEm",
                table: "produtos");

            migrationBuilder.DropColumn(
                name: "ImagemAtualizadaEm",
                table: "Marcas");

            migrationBuilder.DropColumn(
                name: "PedidoMinimoPontos",
                table: "Marcas");

            migrationBuilder.DropColumn(
                name: "PercentualDesconto",
                table: "Marcas");

            migrationBuilder.DropColumn(
                name: "PrazoPagamentoDias",
                table: "Marcas");

            migrationBuilder.DropColumn(
                name: "DataNascimento",
                table: "clientes");

            migrationBuilder.AddColumn<int>(
                name: "EstoqueMinimo",
                table: "produtos",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
