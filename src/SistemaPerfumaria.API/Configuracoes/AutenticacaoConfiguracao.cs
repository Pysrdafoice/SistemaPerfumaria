namespace SistemaPerfumaria.API.Configuracoes;

public sealed class AutenticacaoConfiguracao
{
    /// <summary>
    /// Permite que qualquer visitante crie uma conta em /api/Auth/cadastrar.
    /// Desligado por padrão: todos os usuários enxergam os mesmos dados da loja.
    /// </summary>
    public bool PermitirCadastroPublico { get; set; }
}
