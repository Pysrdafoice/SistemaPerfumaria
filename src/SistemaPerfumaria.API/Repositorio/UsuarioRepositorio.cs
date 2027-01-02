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
        await _contexto.Usuarios.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

    public async Task<Usuario?> ObterPorIdAsync(int id) =>
        await _contexto.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

    public async Task<bool> NomeExisteAsync(string nome) =>
        await _contexto.Usuarios.AnyAsync(u => u.Nome.ToLower() == nome.ToLower());

    public async Task<IReadOnlyList<int>> ListarIdsAtivosAsync(CancellationToken cancelamento = default) =>
        await _contexto.Usuarios
            .Where(u => u.Ativo && u.EmailVerificado)
            .OrderBy(u => u.Id)
            .Select(u => u.Id)
            .ToListAsync(cancelamento);

    public void Adicionar(Usuario usuario) => _contexto.Usuarios.Add(usuario);
}
