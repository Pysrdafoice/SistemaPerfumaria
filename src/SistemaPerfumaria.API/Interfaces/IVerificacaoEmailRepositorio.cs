using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface IVerificacaoEmailRepositorio
{
    /// <summary>Pedido com este resumo de token, junto com a conta.</summary>
    Task<VerificacaoEmail?> ObterPorHashAsync(string tokenHash);

    /// <summary>Pedidos da conta que não foram usados nem substituídos, mesmo que já tenham expirado.</summary>
    Task<List<VerificacaoEmail>> ListarPendentesAsync(int usuarioId);

    /// <summary>Quando foram feitos os pedidos da conta desde o instante informado.</summary>
    Task<List<DateTime>> ListarDatasDesdeAsync(int usuarioId, DateTime desdeUtc);

    void Adicionar(VerificacaoEmail verificacao);
}
