using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly AppDbContext _contexto;

    public UsuarioRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<Usuario?> ObterPorEmailAsync(string email) =>
        await _contexto.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

    public void Adicionar(Usuario usuario) => _contexto.Usuarios.Add(usuario);
}
