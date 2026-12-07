namespace SistemaPerfumaria.Dominio.Entidades;

public class Usuario : EntidadeBase
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;

    public int TentativasDeLoginFalhas { get; set; }
    public DateTime? BloqueadoAte { get; set; }

    public bool EstaBloqueado(DateTime agoraUtc) =>
        BloqueadoAte.HasValue && BloqueadoAte.Value > agoraUtc;

    public void RegistrarFalhaDeLogin(DateTime agoraUtc, int maximoTentativas, TimeSpan duracaoBloqueio)
    {
        TentativasDeLoginFalhas++;

        if (TentativasDeLoginFalhas >= maximoTentativas)
        {
            BloqueadoAte = agoraUtc.Add(duracaoBloqueio);
            TentativasDeLoginFalhas = 0;
        }
    }

    public void RegistrarLoginComSucesso()
    {
        TentativasDeLoginFalhas = 0;
        BloqueadoAte = null;
    }
}
