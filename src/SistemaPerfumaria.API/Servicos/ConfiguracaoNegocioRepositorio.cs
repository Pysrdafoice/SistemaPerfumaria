using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class ConfiguracaoNegocioRepositorio : IConfiguracaoNegocioRepositorio
{
    private readonly AppDbContext _contexto;

    public ConfiguracaoNegocioRepositorio(AppDbContext contexto) => _contexto = contexto;

    public Task<ConfiguracaoNegocio?> ObterPorUsuarioAsync(int usuarioId) =>
        _contexto.ConfiguracoesNegocio
            .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);

    public void Adicionar(ConfiguracaoNegocio configuracao) =>
        _contexto.ConfiguracoesNegocio.Add(configuracao);
}
