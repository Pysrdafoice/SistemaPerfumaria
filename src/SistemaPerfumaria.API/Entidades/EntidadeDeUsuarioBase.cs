namespace SistemaPerfumaria.API.Entidades;

/// <summary>
/// Base de todo registro que pertence a um usuário. O AppDbContext filtra as consultas pelo dono,
/// preenche o UsuarioId com o usuário do token e recusa gravar registro de outra pessoa.
/// </summary>
public abstract class EntidadeDeUsuarioBase : EntidadeBase
{
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
