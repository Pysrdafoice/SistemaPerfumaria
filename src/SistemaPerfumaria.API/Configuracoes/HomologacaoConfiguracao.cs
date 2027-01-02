namespace SistemaPerfumaria.API.Configuracoes;

/// <summary>Seção "Homologacao". Só tem efeito fora de produção.</summary>
public sealed class HomologacaoConfiguracao
{
    /// <summary>Protege as rotas api/homologacao (Homologacao__Segredo). Vazio as deixa fechadas.</summary>
    public string Segredo { get; set; } = string.Empty;

    public void Validar()
    {
        if (!Configuracoes.Segredo.Valido(Segredo))
            throw new InvalidOperationException(
                $"Homologacao:Segredo deve ter pelo menos {Configuracoes.Segredo.TamanhoMinimo} caracteres.");
    }
}
