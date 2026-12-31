namespace SistemaPerfumaria.API.Entidades;

/// <summary>Dados comerciais da loja, pertencentes ao usuário autenticado.</summary>
public class ConfiguracaoNegocio : EntidadeDeUsuarioBase
{
    public string NomeEstabelecimento { get; set; } = string.Empty;
    public string? NomeResponsavel { get; set; }
    public string? Telefone { get; set; }
    public string? Email { get; set; }
    public string? Endereco { get; set; }
}
