
namespace SistemaPerfumaria.API.Entidades;

public class Marca
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public bool Ativa { get; set; } = true;

    public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}
