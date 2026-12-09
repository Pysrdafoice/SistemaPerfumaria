using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface ITokenServico
{
    TokenGerado GerarToken(Usuario usuario);
}
