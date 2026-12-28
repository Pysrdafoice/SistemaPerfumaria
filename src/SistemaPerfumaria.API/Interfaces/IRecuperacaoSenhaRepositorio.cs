using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Interfaces;

public interface IRecuperacaoSenhaRepositorio
{
    /// <summary>Pedidos do usuário que ainda não foram usados nem expiraram, do mais novo para o mais antigo.</summary>
    Task<List<RecuperacaoSenha>> ListarAtivasAsync(int usuarioId, DateTime agoraUtc);

    /// <summary>Quantos pedidos o usuário fez desde o instante informado.</summary>
    Task<int> ContarDesdeAsync(int usuarioId, DateTime desdeUtc);

    void Adicionar(RecuperacaoSenha recuperacao);
}
