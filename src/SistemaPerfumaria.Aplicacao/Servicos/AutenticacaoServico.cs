using SistemaPerfumaria.Aplicacao.DTOs;
using SistemaPerfumaria.Aplicacao.Interfaces;
using SistemaPerfumaria.Dominio.Excecoes;

namespace SistemaPerfumaria.Aplicacao.Servicos;

public class AutenticacaoServico : IAutenticacaoServico
{
    private const int MaximoTentativas = 5;
    private static readonly TimeSpan DuracaoBloqueio = TimeSpan.FromMinutes(15);

    // Mesma mensagem para qualquer falha, para não revelar se o e-mail existe.
    private const string MensagemFalha =
        "E-mail ou senha inválidos, ou acesso temporariamente bloqueado. Tente novamente em alguns minutos.";

    private readonly IUsuarioRepositorio _usuarios;
    private readonly IHashSenhaServico _hash;
    private readonly ITokenServico _tokens;

    public AutenticacaoServico(
        IUsuarioRepositorio usuarios,
        IHashSenhaServico hash,
        ITokenServico tokens)
    {
        _usuarios = usuarios;
        _hash = hash;
        _tokens = tokens;
    }

    public async Task<LoginRespostaDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var agora = DateTime.UtcNow;

        var usuario = await _usuarios.ObterPorEmailAsync(email);

        if (usuario is null || !usuario.Ativo || usuario.EstaBloqueado(agora))
            throw new ExcecaoNaoAutorizada(MensagemFalha);

        if (!_hash.Verificar(usuario.SenhaHash, dto.Senha))
        {
            usuario.RegistrarFalhaDeLogin(agora, MaximoTentativas, DuracaoBloqueio);
            await _usuarios.AtualizarAsync(usuario);
            throw new ExcecaoNaoAutorizada(MensagemFalha);
        }

        usuario.RegistrarLoginComSucesso();
        await _usuarios.AtualizarAsync(usuario);

        var token = _tokens.GerarToken(usuario);
        return new LoginRespostaDto(token.Token, token.ExpiraEmUtc, usuario.Nome);
    }
}
