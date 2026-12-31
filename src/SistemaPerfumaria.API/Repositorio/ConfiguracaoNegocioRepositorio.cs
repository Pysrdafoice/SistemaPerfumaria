using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class ConfiguracaoNegocioRepositorio : IConfiguracaoNegocioRepositorio
{
    private readonly AppDbContext _contexto;

    public ConfiguracaoNegocioRepositorio(AppDbContext contexto) => _contexto = contexto;

    public Task<ConfiguracaoNegocio?> ObterAsync() =>
        _contexto.ConfiguracoesNegocio.FirstOrDefaultAsync();

    public void Adicionar(ConfiguracaoNegocio configuracao) =>
        _contexto.ConfiguracoesNegocio.Add(configuracao);
}
