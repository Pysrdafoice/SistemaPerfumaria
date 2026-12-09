namespace SistemaPerfumaria.API.Enumeracoes;

/// <summary>"Em atraso" não é uma situação gravada: é calculada pela data de vencimento.</summary>
public enum SituacaoParcela
{
    Pendente = 1,
    ParcialmentePaga = 2,
    Paga = 3,
    Cancelada = 4
}
