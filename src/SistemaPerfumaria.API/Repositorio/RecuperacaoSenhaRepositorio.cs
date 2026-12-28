using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class RecuperacaoSenhaRepositorio : IRecuperacaoSenhaRepositorio
{
    private readonly AppDbContext _contexto;

    public RecuperacaoSenhaRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<List<RecuperacaoSenha>> ListarAtivasAsync(int usuarioId, DateTime agoraUtc) =>
        await _contexto.RecuperacoesSenha
            .Where(r => r.UsuarioId == usuarioId && r.UsadoEm == null && r.ExpiraEmUtc > agoraUtc)
            .OrderByDescending(r => r.CriadoEm)
            .ToListAsync();

    public async Task<int> ContarDesdeAsync(int usuarioId, DateTime desdeUtc) =>
        await _contexto.RecuperacoesSenha
            .CountAsync(r => r.UsuarioId == usuarioId && r.CriadoEm >= desdeUtc);

    public void Adicionar(RecuperacaoSenha recuperacao) => _contexto.RecuperacoesSenha.Add(recuperacao);
}
