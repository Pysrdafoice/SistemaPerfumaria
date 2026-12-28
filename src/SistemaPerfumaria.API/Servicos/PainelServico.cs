using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Regras;

namespace SistemaPerfumaria.API.Servicos;

public class PainelServico : IPainelServico
{
    private const int LimitePadraoRanking = 10;
    private const int LimiteMaximoRanking = 50;
    private const int MaximoFatias = 6;

    private readonly IPainelRepositorio _repositorio;

    public PainelServico(IPainelRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<IReadOnlyList<RankingClienteDto>> ObterRankingClientesAsync(
        DateOnly? de, DateOnly? ate, int? limite)
    {
        var (deUtc, ateUtc) = ConverterPeriodo(de, ate);
        var tamanho = Math.Clamp(limite ?? LimitePadraoRanking, 1, LimiteMaximoRanking);

        var compras = await _repositorio.ListarComprasPorClienteAsync(deUtc, ateUtc);

        return compras
            .OrderByDescending(c => c.ValorComprado)
            .ThenBy(c => c.Nome)
            .Take(tamanho)
            .Select(c => new RankingClienteDto(
                c.ClienteId,
                c.Nome,
                c.QuantidadeCompras,
                c.ValorComprado,
                HorarioBrasil.ParaDataLocal(c.UltimaCompraUtc)))
            .ToList();
    }

    public async Task<VendasPorGrupoDto> ObterVendasPorGrupoAsync(DateOnly? de, DateOnly? ate)
    {
        var (deUtc, ateUtc) = ConverterPeriodo(de, ate);
        var itens = await _repositorio.ListarItensVendidosPorGrupoAsync(deUtc, ateUtc);

        return new VendasPorGrupoDto(
            itens.Sum(i => i.Valor),
            Agrupar(itens, i => i.Categoria, "Sem categoria"),
            Agrupar(itens, i => i.Marca, "Sem marca"));
    }

    // Os maiores grupos aparecem por nome; o resto vira uma fatia "Outras".
    private static IReadOnlyList<FatiaVendasDto> Agrupar(
        IReadOnlyList<ItemVendidoGrupo> itens, Func<ItemVendidoGrupo, string?> nomeDoGrupo, string semNome)
    {
        var grupos = itens
            .GroupBy(i => nomeDoGrupo(i) ?? semNome)
            .Select(g => new FatiaVendasDto(g.Key, g.Sum(i => i.Valor), g.Sum(i => i.Quantidade)))
            .Where(f => f.Valor > 0)
            .OrderByDescending(f => f.Valor)
            .ThenBy(f => f.Nome)
            .ToList();

        if (grupos.Count <= MaximoFatias)
            return grupos;

        var principais = grupos.Take(MaximoFatias - 1).ToList();
        var resto = grupos.Skip(MaximoFatias - 1).ToList();
        principais.Add(new FatiaVendasDto("Outras", resto.Sum(f => f.Valor), resto.Sum(f => f.Quantidade)));
        return principais;
    }

    private static (DateTime? DeUtc, DateTime? AteExclusivoUtc) ConverterPeriodo(DateOnly? de, DateOnly? ate)
    {
        if (de.HasValue && ate.HasValue && de.Value > ate.Value)
            throw new InvalidOperationException("A data inicial não pode ser depois da data final.");

        return (
            de.HasValue ? HorarioBrasil.InicioDoDiaUtc(de.Value) : (DateTime?)null,
            ate.HasValue ? HorarioBrasil.InicioDoDiaUtc(ate.Value.AddDays(1)) : (DateTime?)null);
    }
}
