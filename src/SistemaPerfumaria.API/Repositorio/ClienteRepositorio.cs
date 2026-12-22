using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class ClienteRepositorio : IClienteRepositorio
{
    private readonly AppDbContext _contexto;

    public ClienteRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<Cliente>> ListarAsync(string? busca)
    {
        var consulta = _contexto.Clientes.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = PadraoBusca.Contendo(busca.Trim());
            var digitos = new string(busca.Where(char.IsDigit).ToArray());

            consulta = consulta.Where(c =>
                EF.Functions.ILike(c.Nome, termo) ||
                (digitos != "" && c.Telefone.Contains(digitos)));
        }

        return await consulta.OrderBy(c => c.Nome).ToListAsync();
    }

    public async Task<Cliente?> ObterPorIdAsync(int id) =>
        await _contexto.Clientes.FirstOrDefaultAsync(c => c.Id == id);

    public void Adicionar(Cliente cliente) => _contexto.Clientes.Add(cliente);

    public void Remover(Cliente cliente) => _contexto.Clientes.Remove(cliente);
}
