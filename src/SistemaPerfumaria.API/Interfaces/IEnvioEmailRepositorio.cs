using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

public interface IEnvioEmailRepositorio
{
    /// <summary>Registro do usuário atual para o dia, ou nulo se nada foi tentado.</summary>
    Task<EnvioEmail?> ObterAsync(TipoEmail tipo, DateOnly dataReferencia, CancellationToken cancelamento = default);
    void Adicionar(EnvioEmail envio);
}
