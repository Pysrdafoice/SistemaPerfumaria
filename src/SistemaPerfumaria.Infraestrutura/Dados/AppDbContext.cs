using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.Dominio.Entidades;

namespace SistemaPerfumaria.Infraestrutura.Dados;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Marca> Marcas;
    public DbSet<Produto> Produtos;
    public DbSet<Usuario> Usuarios;

}
