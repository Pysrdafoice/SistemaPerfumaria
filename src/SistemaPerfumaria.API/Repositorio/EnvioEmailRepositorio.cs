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

    public void Adicionar(EnvioEmail envio) => _contexto.EnviosEmail.Add(envio);
}
