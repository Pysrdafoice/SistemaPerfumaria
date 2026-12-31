using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaPerfumaria.API.Migrations
{
    /// <inheritdoc />
    public partial class IsolamentoPorUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // UsuarioId entra obrigatório e sem valor padrão: se alguma dessas tabelas tiver dados,
            // a migration falha em vez de atribuir os registros a um dono errado.

            migrationBuilder.DropForeignKey(
                name: "FK_ConfiguracoesNegocio_Usuarios_UsuarioId",
                table: "ConfiguracoesNegocio");

            migrationBuilder.DropForeignKey(
                name: "FK_itens_pedido_compra_pedidos_compra_PedidoCompraId",
                table: "itens_pedido_compra");

            migrationBuilder.DropForeignKey(
                name: "FK_itens_pedido_compra_produtos_ProdutoId",
                table: "itens_pedido_compra");

            migrationBuilder.DropForeignKey(
                name: "FK_itens_venda_produtos_ProdutoId",
                table: "itens_venda");

            migrationBuilder.DropForeignKey(
                name: "FK_itens_venda_vendas_VendaId",
                table: "itens_venda");

            migrationBuilder.DropForeignKey(
                name: "FK_movimentacoes_estoque_produtos_ProdutoId",
                table: "movimentacoes_estoque");

            migrationBuilder.DropForeignKey(
                name: "FK_movimentacoes_estoque_vendas_VendaId",
                table: "movimentacoes_estoque");

            migrationBuilder.DropForeignKey(
                name: "FK_Notas_Usuarios_UsuarioId",
                table: "Notas");

            migrationBuilder.DropForeignKey(
                name: "FK_Notas_clientes_ClienteId",
                table: "Notas");

            migrationBuilder.DropForeignKey(
                name: "FK_pagamentos_parcelas_ParcelaId",
                table: "pagamentos");

            migrationBuilder.DropForeignKey(
                name: "FK_parcelas_vendas_VendaId",
                table: "parcelas");

            migrationBuilder.DropForeignKey(
                name: "FK_pedidos_compra_Marcas_MarcaId",
                table: "pedidos_compra");

            migrationBuilder.DropForeignKey(
                name: "FK_pedidos_compra_despesas_DespesaId",
                table: "pedidos_compra");

            migrationBuilder.DropForeignKey(
                name: "FK_produtos_Marcas_MarcaId",
                table: "produtos");

            migrationBuilder.DropForeignKey(
                name: "FK_produtos_categorias_CategoriaId",
                table: "produtos");

            migrationBuilder.DropForeignKey(
                name: "FK_vendas_clientes_ClienteId",
                table: "vendas");

            migrationBuilder.DropIndex(
                name: "IX_vendas_ChaveIdempotencia",
                table: "vendas");

            migrationBuilder.DropIndex(
                name: "IX_vendas_ClienteId_Situacao",
                table: "vendas");

            migrationBuilder.DropIndex(
                name: "IX_vendas_CriadoEm",
                table: "vendas");

            migrationBuilder.DropIndex(
                name: "IX_vendas_UsuarioId",
                table: "vendas");

            migrationBuilder.DropIndex(
                name: "IX_produtos_CategoriaId",
                table: "produtos");

            migrationBuilder.DropIndex(
                name: "IX_produtos_MarcaId",
                table: "produtos");

            migrationBuilder.DropIndex(
                name: "IX_pedidos_compra_DataFaturamento",
                table: "pedidos_compra");

            migrationBuilder.DropIndex(
                name: "IX_pedidos_compra_DespesaId",
                table: "pedidos_compra");

            migrationBuilder.DropIndex(
                name: "IX_pedidos_compra_MarcaId",
                table: "pedidos_compra");

            migrationBuilder.DropIndex(
                name: "IX_pedidos_compra_Situacao_DataVencimento",
                table: "pedidos_compra");

            migrationBuilder.DropIndex(
                name: "IX_pedidos_compra_UsuarioId",
                table: "pedidos_compra");

            migrationBuilder.DropIndex(
                name: "IX_parcelas_DataVencimento_Situacao",
                table: "parcelas");

            migrationBuilder.DropIndex(
                name: "IX_parcelas_VendaId_Numero",
                table: "parcelas");

            migrationBuilder.DropIndex(
                name: "IX_pagamentos_ChaveIdempotencia",
                table: "pagamentos");

            migrationBuilder.DropIndex(
                name: "IX_pagamentos_DataPagamento",
                table: "pagamentos");

            migrationBuilder.DropIndex(
                name: "IX_pagamentos_ParcelaId",
                table: "pagamentos");

            migrationBuilder.DropIndex(
                name: "IX_pagamentos_UsuarioId",
                table: "pagamentos");

            migrationBuilder.DropIndex(
                name: "IX_Notas_ClienteId",
                table: "Notas");

            migrationBuilder.DropIndex(
                name: "IX_Notas_UsuarioId",
                table: "Notas");

            migrationBuilder.DropIndex(
                name: "IX_movimentacoes_estoque_ProdutoId_CriadoEm",
                table: "movimentacoes_estoque");

            migrationBuilder.DropIndex(
                name: "IX_movimentacoes_estoque_UsuarioId",
                table: "movimentacoes_estoque");

            migrationBuilder.DropIndex(
                name: "IX_movimentacoes_estoque_VendaId",
                table: "movimentacoes_estoque");

            migrationBuilder.DropIndex(
                name: "IX_itens_venda_ProdutoId",
                table: "itens_venda");

            migrationBuilder.DropIndex(
                name: "IX_itens_venda_VendaId",
                table: "itens_venda");

            migrationBuilder.DropIndex(
                name: "IX_itens_pedido_compra_PedidoCompraId",
                table: "itens_pedido_compra");

            migrationBuilder.DropIndex(
                name: "IX_itens_pedido_compra_ProdutoId",
                table: "itens_pedido_compra");

            migrationBuilder.DropIndex(
                name: "IX_imagens_Tipo_RegistroId",
                table: "imagens");

            migrationBuilder.DropIndex(
                name: "IX_despesas_DataDespesa",
                table: "despesas");

            migrationBuilder.DropIndex(
                name: "IX_despesas_UsuarioId",
                table: "despesas");

            migrationBuilder.DropIndex(
                name: "IX_ConfiguracoesNegocio_UsuarioId",
                table: "ConfiguracoesNegocio");

            migrationBuilder.DropIndex(
                name: "IX_clientes_Telefone",
                table: "clientes");

            migrationBuilder.DropIndex(
                name: "IX_categorias_Nome",
                table: "categorias");

            // O EF sugeriu renomear RegistroId para UsuarioId, mas são coisas diferentes:
            // o id do produto viraria o dono da foto.
            migrationBuilder.DropColumn(
                name: "RegistroId",
                table: "imagens");

            migrationBuilder.AddColumn<int>(
                name: "UsuarioId",
                table: "imagens",
                type: "integer",
                nullable: false);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioId",
                table: "produtos",
                type: "integer",
                nullable: false);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioId",
                table: "parcelas",
                type: "integer",
                nullable: false);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioId",
                table: "Marcas",
                type: "integer",
                nullable: false);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioId",
                table: "itens_venda",
                type: "integer",
                nullable: false);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioId",
                table: "itens_pedido_compra",
                type: "integer",
                nullable: false);

            migrationBuilder.AddColumn<int>(
                name: "MarcaId",
                table: "imagens",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProdutoId",
                table: "imagens",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioId",
                table: "clientes",
                type: "integer",
                nullable: false);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioId",
                table: "categorias",
                type: "integer",
                nullable: false);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_vendas_UsuarioId_Id",
                table: "vendas",
                columns: new[] { "UsuarioId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_produtos_UsuarioId_Id",
                table: "produtos",
                columns: new[] { "UsuarioId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_pedidos_compra_UsuarioId_Id",
                table: "pedidos_compra",
                columns: new[] { "UsuarioId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_parcelas_UsuarioId_Id",
                table: "parcelas",
                columns: new[] { "UsuarioId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Marcas_UsuarioId_Id",
                table: "Marcas",
                columns: new[] { "UsuarioId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_despesas_UsuarioId_Id",
                table: "despesas",
                columns: new[] { "UsuarioId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_clientes_UsuarioId_Id",
                table: "clientes",
                columns: new[] { "UsuarioId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_categorias_UsuarioId_Id",
                table: "categorias",
                columns: new[] { "UsuarioId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_vendas_UsuarioId_ChaveIdempotencia",
                table: "vendas",
                columns: new[] { "UsuarioId", "ChaveIdempotencia" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_vendas_UsuarioId_ClienteId_Situacao",
                table: "vendas",
                columns: new[] { "UsuarioId", "ClienteId", "Situacao" });

            migrationBuilder.CreateIndex(
                name: "IX_vendas_UsuarioId_CriadoEm",
                table: "vendas",
                columns: new[] { "UsuarioId", "CriadoEm" });

            migrationBuilder.CreateIndex(
                name: "IX_produtos_UsuarioId_CategoriaId",
                table: "produtos",
                columns: new[] { "UsuarioId", "CategoriaId" });

            migrationBuilder.CreateIndex(
                name: "IX_produtos_UsuarioId_MarcaId",
                table: "produtos",
                columns: new[] { "UsuarioId", "MarcaId" });

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_compra_UsuarioId_DataFaturamento",
                table: "pedidos_compra",
                columns: new[] { "UsuarioId", "DataFaturamento" });

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_compra_UsuarioId_DespesaId",
                table: "pedidos_compra",
                columns: new[] { "UsuarioId", "DespesaId" });

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_compra_UsuarioId_MarcaId",
                table: "pedidos_compra",
                columns: new[] { "UsuarioId", "MarcaId" });

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_compra_UsuarioId_Situacao_DataVencimento",
                table: "pedidos_compra",
                columns: new[] { "UsuarioId", "Situacao", "DataVencimento" });

            migrationBuilder.CreateIndex(
                name: "IX_parcelas_UsuarioId_DataVencimento_Situacao",
                table: "parcelas",
                columns: new[] { "UsuarioId", "DataVencimento", "Situacao" });

            migrationBuilder.CreateIndex(
                name: "IX_parcelas_UsuarioId_VendaId_Numero",
                table: "parcelas",
                columns: new[] { "UsuarioId", "VendaId", "Numero" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pagamentos_UsuarioId_ChaveIdempotencia",
                table: "pagamentos",
                columns: new[] { "UsuarioId", "ChaveIdempotencia" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pagamentos_UsuarioId_DataPagamento",
                table: "pagamentos",
                columns: new[] { "UsuarioId", "DataPagamento" });

            migrationBuilder.CreateIndex(
                name: "IX_pagamentos_UsuarioId_ParcelaId",
                table: "pagamentos",
                columns: new[] { "UsuarioId", "ParcelaId" });

            migrationBuilder.CreateIndex(
                name: "IX_Notas_UsuarioId_ClienteId",
                table: "Notas",
                columns: new[] { "UsuarioId", "ClienteId" });

            migrationBuilder.CreateIndex(
                name: "IX_movimentacoes_estoque_UsuarioId_ProdutoId_CriadoEm",
                table: "movimentacoes_estoque",
                columns: new[] { "UsuarioId", "ProdutoId", "CriadoEm" });

            migrationBuilder.CreateIndex(
                name: "IX_movimentacoes_estoque_UsuarioId_VendaId",
                table: "movimentacoes_estoque",
                columns: new[] { "UsuarioId", "VendaId" });

            migrationBuilder.CreateIndex(
                name: "IX_Marcas_UsuarioId_Nome",
                table: "Marcas",
                columns: new[] { "UsuarioId", "Nome" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_itens_venda_UsuarioId_ProdutoId",
                table: "itens_venda",
                columns: new[] { "UsuarioId", "ProdutoId" });

            migrationBuilder.CreateIndex(
                name: "IX_itens_venda_UsuarioId_VendaId",
                table: "itens_venda",
                columns: new[] { "UsuarioId", "VendaId" });

            migrationBuilder.CreateIndex(
                name: "IX_itens_pedido_compra_UsuarioId_PedidoCompraId",
                table: "itens_pedido_compra",
                columns: new[] { "UsuarioId", "PedidoCompraId" });

            migrationBuilder.CreateIndex(
                name: "IX_itens_pedido_compra_UsuarioId_ProdutoId",
                table: "itens_pedido_compra",
                columns: new[] { "UsuarioId", "ProdutoId" });

            migrationBuilder.CreateIndex(
                name: "IX_imagens_UsuarioId_MarcaId",
                table: "imagens",
                columns: new[] { "UsuarioId", "MarcaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_imagens_UsuarioId_ProdutoId",
                table: "imagens",
                columns: new[] { "UsuarioId", "ProdutoId" },
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_imagens_dono",
                table: "imagens",
                sql: "(\"Tipo\" = 1 AND \"ProdutoId\" IS NOT NULL AND \"MarcaId\" IS NULL) OR (\"Tipo\" = 2 AND \"MarcaId\" IS NOT NULL AND \"ProdutoId\" IS NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_despesas_UsuarioId_DataDespesa",
                table: "despesas",
                columns: new[] { "UsuarioId", "DataDespesa" });

            migrationBuilder.CreateIndex(
                name: "IX_ConfiguracoesNegocio_UsuarioId",
                table: "ConfiguracoesNegocio",
                column: "UsuarioId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_clientes_UsuarioId_Telefone",
                table: "clientes",
                columns: new[] { "UsuarioId", "Telefone" });

            migrationBuilder.CreateIndex(
                name: "IX_categorias_UsuarioId_Nome",
                table: "categorias",
                columns: new[] { "UsuarioId", "Nome" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_categorias_Usuarios_UsuarioId",
                table: "categorias",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_clientes_Usuarios_UsuarioId",
                table: "clientes",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConfiguracoesNegocio_Usuarios_UsuarioId",
                table: "ConfiguracoesNegocio",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_imagens_Marcas_UsuarioId_MarcaId",
                table: "imagens",
                columns: new[] { "UsuarioId", "MarcaId" },
                principalTable: "Marcas",
                principalColumns: new[] { "UsuarioId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_imagens_Usuarios_UsuarioId",
                table: "imagens",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_imagens_produtos_UsuarioId_ProdutoId",
                table: "imagens",
                columns: new[] { "UsuarioId", "ProdutoId" },
                principalTable: "produtos",
                principalColumns: new[] { "UsuarioId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_itens_pedido_compra_Usuarios_UsuarioId",
                table: "itens_pedido_compra",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_itens_pedido_compra_pedidos_compra_UsuarioId_PedidoCompraId",
                table: "itens_pedido_compra",
                columns: new[] { "UsuarioId", "PedidoCompraId" },
                principalTable: "pedidos_compra",
                principalColumns: new[] { "UsuarioId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_itens_pedido_compra_produtos_UsuarioId_ProdutoId",
                table: "itens_pedido_compra",
                columns: new[] { "UsuarioId", "ProdutoId" },
                principalTable: "produtos",
                principalColumns: new[] { "UsuarioId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_itens_venda_Usuarios_UsuarioId",
                table: "itens_venda",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_itens_venda_produtos_UsuarioId_ProdutoId",
                table: "itens_venda",
                columns: new[] { "UsuarioId", "ProdutoId" },
                principalTable: "produtos",
                principalColumns: new[] { "UsuarioId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_itens_venda_vendas_UsuarioId_VendaId",
                table: "itens_venda",
                columns: new[] { "UsuarioId", "VendaId" },
                principalTable: "vendas",
                principalColumns: new[] { "UsuarioId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Marcas_Usuarios_UsuarioId",
                table: "Marcas",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_movimentacoes_estoque_produtos_UsuarioId_ProdutoId",
                table: "movimentacoes_estoque",
                columns: new[] { "UsuarioId", "ProdutoId" },
                principalTable: "produtos",
                principalColumns: new[] { "UsuarioId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_movimentacoes_estoque_vendas_UsuarioId_VendaId",
                table: "movimentacoes_estoque",
                columns: new[] { "UsuarioId", "VendaId" },
                principalTable: "vendas",
                principalColumns: new[] { "UsuarioId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Notas_Usuarios_UsuarioId",
                table: "Notas",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Notas_clientes_UsuarioId_ClienteId",
                table: "Notas",
                columns: new[] { "UsuarioId", "ClienteId" },
                principalTable: "clientes",
                principalColumns: new[] { "UsuarioId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_pagamentos_parcelas_UsuarioId_ParcelaId",
                table: "pagamentos",
                columns: new[] { "UsuarioId", "ParcelaId" },
                principalTable: "parcelas",
                principalColumns: new[] { "UsuarioId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_parcelas_Usuarios_UsuarioId",
                table: "parcelas",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_parcelas_vendas_UsuarioId_VendaId",
                table: "parcelas",
                columns: new[] { "UsuarioId", "VendaId" },
                principalTable: "vendas",
                principalColumns: new[] { "UsuarioId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_pedidos_compra_Marcas_UsuarioId_MarcaId",
                table: "pedidos_compra",
                columns: new[] { "UsuarioId", "MarcaId" },
                principalTable: "Marcas",
                principalColumns: new[] { "UsuarioId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_pedidos_compra_despesas_UsuarioId_DespesaId",
                table: "pedidos_compra",
                columns: new[] { "UsuarioId", "DespesaId" },
                principalTable: "despesas",
                principalColumns: new[] { "UsuarioId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_produtos_Marcas_UsuarioId_MarcaId",
                table: "produtos",
                columns: new[] { "UsuarioId", "MarcaId" },
                principalTable: "Marcas",
                principalColumns: new[] { "UsuarioId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_produtos_Usuarios_UsuarioId",
                table: "produtos",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_produtos_categorias_UsuarioId_CategoriaId",
                table: "produtos",
                columns: new[] { "UsuarioId", "CategoriaId" },
                principalTable: "categorias",
                principalColumns: new[] { "UsuarioId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_vendas_clientes_UsuarioId_ClienteId",
                table: "vendas",
                columns: new[] { "UsuarioId", "ClienteId" },
                principalTable: "clientes",
                principalColumns: new[] { "UsuarioId", "Id" },
                onDelete: ReferentialAction.Restrict);

            // RLS em todas as tabelas do schema public, inclusive o histórico do EF. Sem políticas,
            // a API REST do Supabase não lê nem grava nada. Tabelas criadas em migrations futuras
            // precisam ligar o RLS na própria migration.
            migrationBuilder.Sql("""
                DO $rls$
                DECLARE
                    tabela record;
                BEGIN
                    FOR tabela IN SELECT tablename FROM pg_tables WHERE schemaname = 'public' LOOP
                        EXECUTE format('ALTER TABLE public.%I ENABLE ROW LEVEL SECURITY', tabela.tablename);
                    END LOOP;
                END
                $rls$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_categorias_Usuarios_UsuarioId",
                table: "categorias");

            migrationBuilder.DropForeignKey(
                name: "FK_clientes_Usuarios_UsuarioId",
                table: "clientes");

            migrationBuilder.DropForeignKey(
                name: "FK_ConfiguracoesNegocio_Usuarios_UsuarioId",
                table: "ConfiguracoesNegocio");

            migrationBuilder.DropForeignKey(
                name: "FK_imagens_Marcas_UsuarioId_MarcaId",
                table: "imagens");

            migrationBuilder.DropForeignKey(
                name: "FK_imagens_Usuarios_UsuarioId",
                table: "imagens");

            migrationBuilder.DropForeignKey(
                name: "FK_imagens_produtos_UsuarioId_ProdutoId",
                table: "imagens");

            migrationBuilder.DropForeignKey(
                name: "FK_itens_pedido_compra_Usuarios_UsuarioId",
                table: "itens_pedido_compra");

            migrationBuilder.DropForeignKey(
                name: "FK_itens_pedido_compra_pedidos_compra_UsuarioId_PedidoCompraId",
                table: "itens_pedido_compra");

            migrationBuilder.DropForeignKey(
                name: "FK_itens_pedido_compra_produtos_UsuarioId_ProdutoId",
                table: "itens_pedido_compra");

            migrationBuilder.DropForeignKey(
                name: "FK_itens_venda_Usuarios_UsuarioId",
                table: "itens_venda");

            migrationBuilder.DropForeignKey(
                name: "FK_itens_venda_produtos_UsuarioId_ProdutoId",
                table: "itens_venda");

            migrationBuilder.DropForeignKey(
                name: "FK_itens_venda_vendas_UsuarioId_VendaId",
                table: "itens_venda");

            migrationBuilder.DropForeignKey(
                name: "FK_Marcas_Usuarios_UsuarioId",
                table: "Marcas");

            migrationBuilder.DropForeignKey(
                name: "FK_movimentacoes_estoque_produtos_UsuarioId_ProdutoId",
                table: "movimentacoes_estoque");

            migrationBuilder.DropForeignKey(
                name: "FK_movimentacoes_estoque_vendas_UsuarioId_VendaId",
                table: "movimentacoes_estoque");

            migrationBuilder.DropForeignKey(
                name: "FK_Notas_Usuarios_UsuarioId",
                table: "Notas");

            migrationBuilder.DropForeignKey(
                name: "FK_Notas_clientes_UsuarioId_ClienteId",
                table: "Notas");

            migrationBuilder.DropForeignKey(
                name: "FK_pagamentos_parcelas_UsuarioId_ParcelaId",
                table: "pagamentos");

            migrationBuilder.DropForeignKey(
                name: "FK_parcelas_Usuarios_UsuarioId",
                table: "parcelas");

            migrationBuilder.DropForeignKey(
                name: "FK_parcelas_vendas_UsuarioId_VendaId",
                table: "parcelas");

            migrationBuilder.DropForeignKey(
                name: "FK_pedidos_compra_Marcas_UsuarioId_MarcaId",
                table: "pedidos_compra");

            migrationBuilder.DropForeignKey(
                name: "FK_pedidos_compra_despesas_UsuarioId_DespesaId",
                table: "pedidos_compra");

            migrationBuilder.DropForeignKey(
                name: "FK_produtos_Marcas_UsuarioId_MarcaId",
                table: "produtos");

            migrationBuilder.DropForeignKey(
                name: "FK_produtos_Usuarios_UsuarioId",
                table: "produtos");

            migrationBuilder.DropForeignKey(
                name: "FK_produtos_categorias_UsuarioId_CategoriaId",
                table: "produtos");

            migrationBuilder.DropForeignKey(
                name: "FK_vendas_clientes_UsuarioId_ClienteId",
                table: "vendas");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_vendas_UsuarioId_Id",
                table: "vendas");

            migrationBuilder.DropIndex(
                name: "IX_vendas_UsuarioId_ChaveIdempotencia",
                table: "vendas");

            migrationBuilder.DropIndex(
                name: "IX_vendas_UsuarioId_ClienteId_Situacao",
                table: "vendas");

            migrationBuilder.DropIndex(
                name: "IX_vendas_UsuarioId_CriadoEm",
                table: "vendas");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_produtos_UsuarioId_Id",
                table: "produtos");

            migrationBuilder.DropIndex(
                name: "IX_produtos_UsuarioId_CategoriaId",
                table: "produtos");

            migrationBuilder.DropIndex(
                name: "IX_produtos_UsuarioId_MarcaId",
                table: "produtos");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_pedidos_compra_UsuarioId_Id",
                table: "pedidos_compra");

            migrationBuilder.DropIndex(
                name: "IX_pedidos_compra_UsuarioId_DataFaturamento",
                table: "pedidos_compra");

            migrationBuilder.DropIndex(
                name: "IX_pedidos_compra_UsuarioId_DespesaId",
                table: "pedidos_compra");

            migrationBuilder.DropIndex(
                name: "IX_pedidos_compra_UsuarioId_MarcaId",
                table: "pedidos_compra");

            migrationBuilder.DropIndex(
                name: "IX_pedidos_compra_UsuarioId_Situacao_DataVencimento",
                table: "pedidos_compra");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_parcelas_UsuarioId_Id",
                table: "parcelas");

            migrationBuilder.DropIndex(
                name: "IX_parcelas_UsuarioId_DataVencimento_Situacao",
                table: "parcelas");

            migrationBuilder.DropIndex(
                name: "IX_parcelas_UsuarioId_VendaId_Numero",
                table: "parcelas");

            migrationBuilder.DropIndex(
                name: "IX_pagamentos_UsuarioId_ChaveIdempotencia",
                table: "pagamentos");

            migrationBuilder.DropIndex(
                name: "IX_pagamentos_UsuarioId_DataPagamento",
                table: "pagamentos");

            migrationBuilder.DropIndex(
                name: "IX_pagamentos_UsuarioId_ParcelaId",
                table: "pagamentos");

            migrationBuilder.DropIndex(
                name: "IX_Notas_UsuarioId_ClienteId",
                table: "Notas");

            migrationBuilder.DropIndex(
                name: "IX_movimentacoes_estoque_UsuarioId_ProdutoId_CriadoEm",
                table: "movimentacoes_estoque");

            migrationBuilder.DropIndex(
                name: "IX_movimentacoes_estoque_UsuarioId_VendaId",
                table: "movimentacoes_estoque");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Marcas_UsuarioId_Id",
                table: "Marcas");

            migrationBuilder.DropIndex(
                name: "IX_Marcas_UsuarioId_Nome",
                table: "Marcas");

            migrationBuilder.DropIndex(
                name: "IX_itens_venda_UsuarioId_ProdutoId",
                table: "itens_venda");

            migrationBuilder.DropIndex(
                name: "IX_itens_venda_UsuarioId_VendaId",
                table: "itens_venda");

            migrationBuilder.DropIndex(
                name: "IX_itens_pedido_compra_UsuarioId_PedidoCompraId",
                table: "itens_pedido_compra");

            migrationBuilder.DropIndex(
                name: "IX_itens_pedido_compra_UsuarioId_ProdutoId",
                table: "itens_pedido_compra");

            migrationBuilder.DropIndex(
                name: "IX_imagens_UsuarioId_MarcaId",
                table: "imagens");

            migrationBuilder.DropIndex(
                name: "IX_imagens_UsuarioId_ProdutoId",
                table: "imagens");

            migrationBuilder.DropCheckConstraint(
                name: "CK_imagens_dono",
                table: "imagens");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_despesas_UsuarioId_Id",
                table: "despesas");

            migrationBuilder.DropIndex(
                name: "IX_despesas_UsuarioId_DataDespesa",
                table: "despesas");

            migrationBuilder.DropIndex(
                name: "IX_ConfiguracoesNegocio_UsuarioId",
                table: "ConfiguracoesNegocio");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_clientes_UsuarioId_Id",
                table: "clientes");

            migrationBuilder.DropIndex(
                name: "IX_clientes_UsuarioId_Telefone",
                table: "clientes");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_categorias_UsuarioId_Id",
                table: "categorias");

            migrationBuilder.DropIndex(
                name: "IX_categorias_UsuarioId_Nome",
                table: "categorias");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "produtos");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "parcelas");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "Marcas");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "itens_venda");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "itens_pedido_compra");

            migrationBuilder.DropColumn(
                name: "MarcaId",
                table: "imagens");

            migrationBuilder.DropColumn(
                name: "ProdutoId",
                table: "imagens");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "clientes");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "categorias");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "imagens");

            migrationBuilder.AddColumn<int>(
                name: "RegistroId",
                table: "imagens",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_vendas_ChaveIdempotencia",
                table: "vendas",
                column: "ChaveIdempotencia",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_vendas_ClienteId_Situacao",
                table: "vendas",
                columns: new[] { "ClienteId", "Situacao" });

            migrationBuilder.CreateIndex(
                name: "IX_vendas_CriadoEm",
                table: "vendas",
                column: "CriadoEm");

            migrationBuilder.CreateIndex(
                name: "IX_vendas_UsuarioId",
                table: "vendas",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_produtos_CategoriaId",
                table: "produtos",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_produtos_MarcaId",
                table: "produtos",
                column: "MarcaId");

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
                name: "IX_parcelas_DataVencimento_Situacao",
                table: "parcelas",
                columns: new[] { "DataVencimento", "Situacao" });

            migrationBuilder.CreateIndex(
                name: "IX_parcelas_VendaId_Numero",
                table: "parcelas",
                columns: new[] { "VendaId", "Numero" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pagamentos_ChaveIdempotencia",
                table: "pagamentos",
                column: "ChaveIdempotencia",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pagamentos_DataPagamento",
                table: "pagamentos",
                column: "DataPagamento");

            migrationBuilder.CreateIndex(
                name: "IX_pagamentos_ParcelaId",
                table: "pagamentos",
                column: "ParcelaId");

            migrationBuilder.CreateIndex(
                name: "IX_pagamentos_UsuarioId",
                table: "pagamentos",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Notas_ClienteId",
                table: "Notas",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Notas_UsuarioId",
                table: "Notas",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_movimentacoes_estoque_ProdutoId_CriadoEm",
                table: "movimentacoes_estoque",
                columns: new[] { "ProdutoId", "CriadoEm" });

            migrationBuilder.CreateIndex(
                name: "IX_movimentacoes_estoque_UsuarioId",
                table: "movimentacoes_estoque",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_movimentacoes_estoque_VendaId",
                table: "movimentacoes_estoque",
                column: "VendaId");

            migrationBuilder.CreateIndex(
                name: "IX_itens_venda_ProdutoId",
                table: "itens_venda",
                column: "ProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_itens_venda_VendaId",
                table: "itens_venda",
                column: "VendaId");

            migrationBuilder.CreateIndex(
                name: "IX_itens_pedido_compra_PedidoCompraId",
                table: "itens_pedido_compra",
                column: "PedidoCompraId");

            migrationBuilder.CreateIndex(
                name: "IX_itens_pedido_compra_ProdutoId",
                table: "itens_pedido_compra",
                column: "ProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_imagens_Tipo_RegistroId",
                table: "imagens",
                columns: new[] { "Tipo", "RegistroId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_despesas_DataDespesa",
                table: "despesas",
                column: "DataDespesa");

            migrationBuilder.CreateIndex(
                name: "IX_despesas_UsuarioId",
                table: "despesas",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_ConfiguracoesNegocio_UsuarioId",
                table: "ConfiguracoesNegocio",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_clientes_Telefone",
                table: "clientes",
                column: "Telefone");

            migrationBuilder.CreateIndex(
                name: "IX_categorias_Nome",
                table: "categorias",
                column: "Nome",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ConfiguracoesNegocio_Usuarios_UsuarioId",
                table: "ConfiguracoesNegocio",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_itens_pedido_compra_pedidos_compra_PedidoCompraId",
                table: "itens_pedido_compra",
                column: "PedidoCompraId",
                principalTable: "pedidos_compra",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_itens_pedido_compra_produtos_ProdutoId",
                table: "itens_pedido_compra",
                column: "ProdutoId",
                principalTable: "produtos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_itens_venda_produtos_ProdutoId",
                table: "itens_venda",
                column: "ProdutoId",
                principalTable: "produtos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_itens_venda_vendas_VendaId",
                table: "itens_venda",
                column: "VendaId",
                principalTable: "vendas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_movimentacoes_estoque_produtos_ProdutoId",
                table: "movimentacoes_estoque",
                column: "ProdutoId",
                principalTable: "produtos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_movimentacoes_estoque_vendas_VendaId",
                table: "movimentacoes_estoque",
                column: "VendaId",
                principalTable: "vendas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Notas_Usuarios_UsuarioId",
                table: "Notas",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Notas_clientes_ClienteId",
                table: "Notas",
                column: "ClienteId",
                principalTable: "clientes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_pagamentos_parcelas_ParcelaId",
                table: "pagamentos",
                column: "ParcelaId",
                principalTable: "parcelas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_parcelas_vendas_VendaId",
                table: "parcelas",
                column: "VendaId",
                principalTable: "vendas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_pedidos_compra_Marcas_MarcaId",
                table: "pedidos_compra",
                column: "MarcaId",
                principalTable: "Marcas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_pedidos_compra_despesas_DespesaId",
                table: "pedidos_compra",
                column: "DespesaId",
                principalTable: "despesas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_produtos_Marcas_MarcaId",
                table: "produtos",
                column: "MarcaId",
                principalTable: "Marcas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_produtos_categorias_CategoriaId",
                table: "produtos",
                column: "CategoriaId",
                principalTable: "categorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_vendas_clientes_ClienteId",
                table: "vendas",
                column: "ClienteId",
                principalTable: "clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
