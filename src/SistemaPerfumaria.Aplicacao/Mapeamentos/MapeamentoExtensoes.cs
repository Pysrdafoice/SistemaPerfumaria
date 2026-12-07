using SistemaPerfumaria.Aplicacao.DTOs;
using SistemaPerfumaria.Dominio.Entidades;

namespace SistemaPerfumaria.Aplicacao.Mapeamentos;

public static class MapeamentoExtensoes
{
    public static MarcaDto ParaDto(this Marca marca) =>
        new(marca.Id, marca.Nome, marca.Ativa);

    public static ProdutoDto ParaDto(this Produto produto) =>
        new(
            produto.Id,
            produto.Nome,
            produto.Descricao,
            produto.CodigoInterno,
            produto.MarcaId,
            produto.Marca.Nome,
            produto.PrecoCusto,
            produto.PrecoVenda,
            produto.QuantidadeEstoque,
            produto.EstoqueMinimo,
            produto.Ativo);
}
