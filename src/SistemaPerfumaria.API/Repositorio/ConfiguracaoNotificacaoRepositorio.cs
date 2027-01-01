using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

// O isolamento por usuário vem do filtro global do AppDbContext.
public class ConfiguracaoNotificacaoRepositorio : IConfiguracaoNotificacaoRepositorio
{
    private readonly AppDbContext _contexto;

    public ConfiguracaoNotificacaoRepositorio(AppDbContext contexto) => _contexto = contexto;

    public Task<ConfiguracaoNotificacao?> ObterAsync(CancellationToken cancelamento = default) =>
        _contexto.ConfiguracoesNotificacao.FirstOrDefaultAsync(cancelamento);

    public void Adicionar(ConfiguracaoNotificacao configuracao) =>
        _contexto.ConfiguracoesNotificacao.Add(configuracao);

    public void Descartar(ConfiguracaoNotificacao configuracao) =>
        _contexto.Entry(configuracao).State = EntityState.Detached;
}
