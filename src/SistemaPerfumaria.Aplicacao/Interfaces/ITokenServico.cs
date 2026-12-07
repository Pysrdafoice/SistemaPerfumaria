using SistemaPerfumaria.Aplicacao.DTOs;
using SistemaPerfumaria.Dominio.Entidades;

namespace SistemaPerfumaria.Aplicacao.Interfaces;

public interface ITokenServico
{
    TokenGerado GerarToken(Usuario usuario);
}
