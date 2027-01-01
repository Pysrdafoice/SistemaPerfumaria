using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class PendenciaRepositorio : IPendenciaRepositorio
{
    private readonly AppDbContext _contexto;

    public PendenciaRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<BoletoPendente>> ListarBoletosAsync(
        DateOnly ate, CancellationToken cancelamento = default) =>
        await _contexto.PedidosCompra
            .AsNoTracking()
            .Where(p => p.Situacao == SituacaoPedidoCompra.AguardandoPagamento && p.DataVencimento <= ate)
            .Select(p => new BoletoPendente(
                p.Id, p.Marca.Nome, p.Itens.Sum(i => i.CustoUnitario * i.Quantidade), p.DataVencimento))
            .ToListAsync(cancelamento);

    public async Task<IReadOnlyList<ParcelaPendente>> ListarParcelasAsync(
        DateOnly ate, CancellationToken cancelamento = default) =>
        await _contexto.Parcelas
            .AsNoTracking()
            .Where(p => p.DataVencimento <= ate &&
                (p.Situacao == SituacaoParcela.Pendente || p.Situacao == SituacaoParcela.ParcialmentePaga))
            .Select(p => new ParcelaPendente(
                p.Id, p.Venda.Cliente != null ? p.Venda.Cliente.Nome : null,
                p.Valor - p.ValorPago, p.DataVencimento))
            .ToListAsync(cancelamento);

    public async Task<IReadOnlyList<ProdutoEmFalta>> ListarProdutosEmFaltaAsync(
        CancellationToken cancelamento = default) =>
        await _contexto.Produtos
            .AsNoTracking()
            .Where(p => p.Ativo && p.QuantidadeEstoque <= Produto.EstoqueMinimo)
            .Select(p => new ProdutoEmFalta(p.Id, p.Nome, p.QuantidadeEstoque))
            .ToListAsync(cancelamento);

    public async Task<IReadOnlyList<Aniversariante>> ListarAniversariantesAsync(
        DateOnly dia, CancellationToken cancelamento = default)
    {
        // Quem nasceu em 29/02 é lembrado em 28/02 nos anos sem esse dia, como na tela de clientes.
        var incluiDia29 = dia is { Month: 2, Day: 28 } && !DateTime.IsLeapYear(dia.Year);

        return await _contexto.Clientes
            .AsNoTracking()
            .Where(c => c.Ativo && c.DataNascimento != null &&
                c.DataNascimento.Value.Month == dia.Month &&
                (c.DataNascimento.Value.Day == dia.Day || (incluiDia29 && c.DataNascimento.Value.Day == 29)))
            .Select(c => new Aniversariante(c.Id, c.Nome))
            .ToListAsync(cancelamento);
    }
}
