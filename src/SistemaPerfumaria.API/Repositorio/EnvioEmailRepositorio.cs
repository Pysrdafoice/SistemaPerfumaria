using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

// O isolamento por usuário vem do filtro global do AppDbContext.
public class EnvioEmailRepositorio : IEnvioEmailRepositorio
{
    private readonly AppDbContext _contexto;

    public EnvioEmailRepositorio(AppDbContext contexto) => _contexto = contexto;

    public Task<EnvioEmail?> ObterAsync(
        TipoEmail tipo, DateOnly dataReferencia, CancellationToken cancelamento = default) =>
        _contexto.EnviosEmail.FirstOrDefaultAsync(
            e => e.Tipo == tipo && e.DataReferencia == dataReferencia, cancelamento);

    public Task<List<EnvioEmail>> ListarRecentesAsync(
        TipoEmail tipo, int quantidade, CancellationToken cancelamento = default) =>
        _contexto.EnviosEmail.AsNoTracking()
            .Where(e => e.Tipo == tipo)
            .OrderByDescending(e => e.DataReferencia)
            .Take(quantidade)
            .ToListAsync(cancelamento);

    public void Adicionar(EnvioEmail envio) => _contexto.EnviosEmail.Add(envio);

    public Task ConfirmarEntregaAsync(string identificador, DateTime em) =>
        Aceitos(identificador).ExecuteUpdateAsync(e => e
            .SetProperty(x => x.Status, StatusEnvioEmail.Entregue)
            .SetProperty(x => x.EntregueEm, em));

    public Task RegistrarRecusaAsync(string identificador, string motivo) =>
        Aceitos(identificador).ExecuteUpdateAsync(e => e
            .SetProperty(x => x.Status, StatusEnvioEmail.Falhou)
            .SetProperty(x => x.Erro, motivo));

    /// <summary>Sem o filtro de usuário, porque o aviso do provedor não tem login. O envio devolve o identificador
    /// entre &lt; e &gt;, e o aviso pode vir sem eles.</summary>
    private IQueryable<EnvioEmail> Aceitos(string identificador)
    {
        var puro = identificador.Trim('<', '>');
        var completo = $"<{puro}>";
        return _contexto.EnviosEmail.IgnoreQueryFilters().Where(e =>
            e.Status == StatusEnvioEmail.Enviado
            && (e.IdentificadorProvedor == puro || e.IdentificadorProvedor == completo));
    }
}
