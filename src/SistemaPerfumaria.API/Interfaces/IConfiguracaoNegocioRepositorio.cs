using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface IConfiguracaoNegocioRepositorio
{
    Task<ConfiguracaoNegocio?> ObterPorUsuarioAsync(int usuarioId);
    void Adicionar(ConfiguracaoNegocio configuracao);
}
