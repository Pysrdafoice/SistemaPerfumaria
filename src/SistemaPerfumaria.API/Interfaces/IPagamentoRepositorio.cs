using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface IPagamentoRepositorio
{
    Task<Pagamento?> ObterPorChaveAsync(Guid chaveIdempotencia);
}
