namespace SistemaPerfumaria.API.Interfaces;

/// <summary>
/// Os repositórios só preparam as alterações; quem grava no banco é a unidade de trabalho.
/// Assim, operações com vários registros (como a venda) podem ser salvas juntas ou não salvas.
/// </summary>
public interface IUnidadeDeTrabalho
{
    Task<int> SalvarAsync();
    Task ExecutarEmTransacaoAsync(Func<Task> operacao);
}
