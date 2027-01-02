using Microsoft.EntityFrameworkCore;
using Npgsql;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.Tests;

/// <summary>Garantias do próprio banco e do AppDbContext, sem passar pela API.</summary>
public class BancoEContextoTests : IClassFixture<AmbienteDeTeste>
{
    private readonly AmbienteDeTeste _api;

    public BancoEContextoTests(AmbienteDeTeste api) => _api = api;

    private const string TabelasDeDados =
        "SELECT tablename FROM pg_tables WHERE schemaname = 'public' " +
        "AND tablename NOT IN ('Usuarios', '__EFMigrationsHistory', 'registros_auditoria', 'execucoes_resumo')";

    [Fact]
    public async Task Toda_tabela_de_dados_tem_UsuarioId_obrigatorio_com_FK_e_indice()
    {
        Assert.Equal(20, (await _api.ConsultarAsync(TabelasDeDados)).Count);

        var semColuna = await _api.ConsultarAsync($"""
            SELECT t.tablename FROM ({TabelasDeDados}) t WHERE NOT EXISTS (
                SELECT 1 FROM information_schema.columns c WHERE c.table_schema = 'public'
                AND c.table_name = t.tablename AND c.column_name = 'UsuarioId'
                AND c.is_nullable = 'NO' AND c.column_default IS NULL)
            """);
        Assert.Empty(semColuna);

        var semFk = await _api.ConsultarAsync($"""
            SELECT t.tablename FROM ({TabelasDeDados}) t WHERE NOT EXISTS (
                SELECT 1 FROM pg_constraint k
                JOIN pg_attribute a ON a.attrelid = k.conrelid AND a.attnum = k.conkey[1]
                WHERE k.contype = 'f' AND k.conrelid = format('public.%I', t.tablename)::regclass
                AND k.confrelid = 'public."Usuarios"'::regclass AND cardinality(k.conkey) = 1 AND a.attname = 'UsuarioId')
            """);
        Assert.Empty(semFk);

        var semIndice = await _api.ConsultarAsync($"""
            SELECT t.tablename FROM ({TabelasDeDados}) t WHERE NOT EXISTS (
                SELECT 1 FROM pg_index i
                JOIN pg_attribute a ON a.attrelid = i.indrelid AND a.attnum = i.indkey[0]
                WHERE i.indrelid = format('public.%I', t.tablename)::regclass AND a.attname = 'UsuarioId')
            """);
        Assert.Empty(semIndice);
    }

    [Fact]
    public async Task Todo_indice_unico_de_dados_e_por_usuario()
    {
        var globais = await _api.ConsultarAsync($"""
            SELECT i.indexrelid::regclass::text FROM pg_index i
            JOIN ({TabelasDeDados}) t ON i.indrelid = format('public.%I', t.tablename)::regclass
            WHERE i.indisunique AND NOT i.indisprimary AND NOT EXISTS (
                SELECT 1 FROM pg_attribute a WHERE a.attrelid = i.indrelid
                AND a.attnum = ANY (i.indkey) AND a.attname = 'UsuarioId')
            """);
        Assert.Empty(globais);

        var deUsuarios = await _api.ConsultarAsync(
            "SELECT indexname FROM pg_indexes WHERE tablename = 'Usuarios' AND indexdef LIKE 'CREATE UNIQUE%'");
        Assert.Contains(deUsuarios, i => i[0] == "IX_Usuarios_Nome");
        Assert.Contains(deUsuarios, i => i[0] == "IX_Usuarios_Email");
    }

    [Fact]
    public async Task RLS_esta_ligado_em_todas_as_tabelas_inclusive_o_historico_do_EF()
    {
        var tabelas = await _api.ConsultarAsync(
            "SELECT relname, relrowsecurity FROM pg_class WHERE relkind = 'r' AND relnamespace = 'public'::regnamespace");
        Assert.Equal(24, tabelas.Count);
        Assert.Contains(tabelas, t => t[0] == "__EFMigrationsHistory");
        Assert.All(tabelas, t => Assert.Equal("True", t[1]));
    }

    [Fact]
    public async Task Banco_recusa_qualquer_referencia_a_registro_de_outro_usuario()
    {
        var relacionamentos = await _api.ConsultarAsync("""
            SELECT k.conrelid::regclass::text, a.attname, k.confrelid::regclass::text, cardinality(k.conkey), k.conname
            FROM pg_constraint k
            JOIN pg_attribute a ON a.attrelid = k.conrelid AND a.attnum = k.conkey[cardinality(k.conkey)]
            WHERE k.contype = 'f' AND k.connamespace = 'public'::regnamespace
            AND k.confrelid <> 'public."Usuarios"'::regclass
            """);
        Assert.Equal(16, relacionamentos.Count);

        await using var conexao = new NpgsqlConnection(_api.Conexao);
        await conexao.OpenAsync();
        foreach (var r in relacionamentos)
        {
            Assert.Equal("2", r[3]);
            // Aponta um registro de A para um registro de B, que existe.
            await using var comando = new NpgsqlCommand($"""
                UPDATE {r[0]} SET "{r[1]}" = (SELECT min("Id") FROM {r[2]} WHERE "UsuarioId" = {_api.UsuarioB.Id})
                WHERE "Id" = (SELECT min("Id") FROM {r[0]} WHERE "UsuarioId" = {_api.UsuarioA.Id} AND "{r[1]}" IS NOT NULL)
                """, conexao);
            var erro = await Record.ExceptionAsync(() => comando.ExecuteNonQueryAsync());
            Assert.True(erro is PostgresException, $"{r[4]} aceitou a referência cruzada.");
            var postgres = (PostgresException)erro!;
            Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, postgres.SqlState);
            Assert.Equal(r[4], postgres.ConstraintName);
        }
    }

    [Fact]
    public async Task Consulta_filtra_pelo_dono_inclusive_FindAsync_e_sem_usuario_nao_devolve_nada()
    {
        await using var deB = _api.CriarContexto(_api.UsuarioB.Id);
        Assert.Null(await deB.Clientes.FindAsync(_api.DadosA.Cliente));
        Assert.All(await deB.ItensVenda.ToListAsync(), i => Assert.Equal(_api.UsuarioB.Id, i.UsuarioId));

        await using var semLogin = _api.CriarContexto(null);
        // Sem usuário, nem o registro de auditoria sem dono aparece.
        semLogin.RegistrosAuditoria.Add(new RegistroAuditoria { Entidade = "Teste", Descricao = "sem dono" });
        await semLogin.SaveChangesAsync();
        Assert.Empty(await semLogin.Clientes.ToListAsync());
        Assert.Empty(await semLogin.RegistrosAuditoria.ToListAsync());
    }

    [Fact]
    public async Task Toda_entidade_do_modelo_tem_filtro_menos_as_das_rotas_sem_login()
    {
        await using var contexto = _api.CriarContexto(null);
        var semFiltro = contexto.Model.GetEntityTypes()
            .Where(t => t.GetQueryFilter() is null)
            .Select(t => t.ClrType.Name)
            .Order();
        Assert.Equal(new[] { nameof(ExecucaoResumo), nameof(RecuperacaoSenha), nameof(Usuario), nameof(VerificacaoEmail) }, semFiltro);
    }

    [Fact]
    public async Task Salvar_preenche_o_dono_e_recusa_gravar_sem_usuario_ou_por_outro()
    {
        await using (var deA = _api.CriarContexto(_api.UsuarioA.Id))
        {
            var nota = new Nota { Topico = "automática" };
            deA.Notas.Add(nota);
            await deA.SaveChangesAsync();
            Assert.Equal(_api.UsuarioA.Id, nota.UsuarioId);

            deA.Notas.Add(new Nota { Topico = "de B", UsuarioId = _api.UsuarioB.Id });
            await Assert.ThrowsAsync<InvalidOperationException>(() => deA.SaveChangesAsync());
            Assert.Throws<InvalidOperationException>(() => deA.SaveChanges());
        }

        await using (var semLogin = _api.CriarContexto(null))
        {
            semLogin.Notas.Add(new Nota { Topico = "sem dono" });
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => semLogin.SaveChangesAsync());
        }

        await using (var deB = _api.CriarContexto(_api.UsuarioB.Id))
        {
            // Registro de A anexado à mão, sem consulta.
            deB.Entry(new Nota { Id = _api.DadosA.Nota, UsuarioId = _api.UsuarioA.Id }).State = EntityState.Deleted;
            await Assert.ThrowsAsync<InvalidOperationException>(() => deB.SaveChangesAsync());
        }

        await using (var deB = _api.CriarContexto(_api.UsuarioB.Id))
        {
            // Mesmo mentindo o dono, o UPDATE não pode alcançar a linha de A.
            var falsa = new Nota { Id = _api.DadosA.Nota, UsuarioId = _api.UsuarioB.Id, Topico = "invadida" };
            deB.Entry(falsa).State = EntityState.Modified;
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => deB.SaveChangesAsync());
            deB.Entry(falsa).State = EntityState.Deleted;
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => deB.SaveChangesAsync());
        }

        var linha = await _api.ConsultarAsync($"SELECT \"UsuarioId\", \"Topico\" FROM \"Notas\" WHERE \"Id\" = {_api.DadosA.Nota}");
        Assert.Equal(new[] { _api.UsuarioA.Id.ToString(), "Nota Exclusivo-A" }, linha[0]);
    }
}
