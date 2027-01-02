using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class VerificacaoEmailRepositorio : IVerificacaoEmailRepositorio
{
    private readonly AppDbContext _contexto;

    public VerificacaoEmailRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<VerificacaoEmail?> ObterPorHashAsync(string tokenHash) =>
        await _contexto.VerificacoesEmail
            .Include(v => v.Usuario)
            .FirstOrDefaultAsync(v => v.TokenHash == tokenHash);

    public async Task<List<VerificacaoEmail>> ListarPendentesAsync(int usuarioId) =>
        await _contexto.VerificacoesEmail
            .Where(v => v.UsuarioId == usuarioId && v.UsadoEm == null && v.InvalidadoEm == null)
            .ToListAsync();

    public async Task<List<DateTime>> ListarDatasDesdeAsync(int usuarioId, DateTime desdeUtc) =>
        await _contexto.VerificacoesEmail
            .Where(v => v.UsuarioId == usuarioId && v.CriadoEm >= desdeUtc)
            .Select(v => v.CriadoEm)
            .ToListAsync();

    public void Adicionar(VerificacaoEmail verificacao) => _contexto.VerificacoesEmail.Add(verificacao);
}
