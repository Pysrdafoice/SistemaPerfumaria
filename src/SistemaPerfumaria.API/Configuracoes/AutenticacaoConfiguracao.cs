namespace SistemaPerfumaria.API.Configuracoes;

public sealed class AutenticacaoConfiguracao
{
    /// <summary>
    /// Permite que qualquer visitante crie uma conta em /api/Auth/cadastrar.
    /// Desligado por padrão: só o administrador cria contas. Cada conta enxerga apenas os próprios dados.
    /// </summary>
    public bool PermitirCadastroPublico { get; set; }
}
