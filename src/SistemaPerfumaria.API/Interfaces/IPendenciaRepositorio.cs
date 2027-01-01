using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.API.Interfaces;

/// <summary>
/// Consultas de leitura que alimentam as notificações. Trazem só o que está pendente do usuário atual
/// e só as colunas usadas na mensagem.
/// </summary>
public interface IPendenciaRepositorio
{
    /// <summary>Boletos não pagos que vencem até a data, inclusive os já vencidos.</summary>
    Task<IReadOnlyList<BoletoPendente>> ListarBoletosAsync(DateOnly ate, CancellationToken cancelamento = default);

    /// <summary>Parcelas com saldo que vencem até a data, inclusive as já vencidas.</summary>
    Task<IReadOnlyList<ParcelaPendente>> ListarParcelasAsync(DateOnly ate, CancellationToken cancelamento = default);

    /// <summary>Produtos ativos no estoque mínimo ou abaixo dele.</summary>
    Task<IReadOnlyList<ProdutoEmFalta>> ListarProdutosEmFaltaAsync(CancellationToken cancelamento = default);

    /// <summary>Clientes ativos que fazem aniversário no dia.</summary>
    Task<IReadOnlyList<Aniversariante>> ListarAniversariantesAsync(DateOnly dia, CancellationToken cancelamento = default);
}
