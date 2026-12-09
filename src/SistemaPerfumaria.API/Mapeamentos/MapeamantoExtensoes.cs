using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;

public static class MapeamentoExtensoes
{
    // ... mantenha aqui o ParaDto(this Produto produto) que já existe ...

    public static ClienteDto ParaDto(this Cliente cliente)
    {
        return new ClienteDto(
            cliente.Id,
            cliente.Nome,
            cliente.Telefone,
            cliente.Email,
            cliente.Nivel,
            cliente.Ativo,
            cliente.DataCadastro,
            cliente.Observacao
        );
    }

    public static MarcaDto ParaDto(this Marca marca)
    {
        return new MarcaDto(
            marca.Id,
            marca.Nome,
            marca.Ativa
        );
    }

    // O parâmetro opcional resolve tanto movimentacao.ParaDto() quanto movimentacao.ParaDto(nomeUsuario)
    public static MovimentacaoEstoqueDto ParaDto(
        this MovimentacaoEstoque movimentacao,
        string? nomeUsuario = null)
    {
        return new MovimentacaoEstoqueDto(
            movimentacao.Id,
            movimentacao.ProdutoId,
            movimentacao.Produto?.Nome ?? string.Empty,
            movimentacao.Tipo,
            movimentacao.Quantidade,
            nomeUsuario ?? movimentacao.Usuario?.Nome ?? string.Empty,
            movimentacao.CriadoEm
        // ajuste a ordem e os campos conforme EstoqueDtos.cs
        );
    }

    public static AlertaEstoqueDto ParaAlertaDto(this Produto produto)
    {
        // confira em EstoqueDtos.cs se o nome exato do tipo é AlertaEstoqueDto ou ProdutoAlertaDto
        return new AlertaEstoqueDto(
            produto.Id,
            produto.Nome,
            produto.QuantidadeEstoque,
            produto.EstoqueMinimo
        // ajuste conforme o construtor/propriedades do DTO de alerta


        );
    }
}