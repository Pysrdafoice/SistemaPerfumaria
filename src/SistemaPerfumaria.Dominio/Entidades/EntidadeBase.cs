namespace SistemaPerfumaria.Dominio.Entidades;

public abstract class EntidadeBase
{
    public int Id { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
