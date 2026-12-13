namespace SistemaPerfumaria.API.Entidades;

/// <summary>Anotação interna da loja, opcionalmente vinculada a um cliente.</summary>
public class Nota : EntidadeBase
{
    public string? Topico { get; set; }
    public string? Texto { get; set; }

    public int? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
