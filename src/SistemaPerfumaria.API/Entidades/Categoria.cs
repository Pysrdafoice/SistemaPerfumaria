using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Entidades;

public class Categoria : EntidadeDeUsuarioBase
{
    public string Nome { get; set; } = string.Empty;
    public bool Ativa { get; set; } = true;

    public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}
