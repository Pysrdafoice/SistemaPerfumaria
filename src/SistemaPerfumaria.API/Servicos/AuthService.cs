using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Servicos;

public class AuthService : IAuthService
{
    private const int TamanhoMinimoSenha = 10;
    private const string MensagemFalhaLogin = "E-mail ou senha inválidos.";

    private readonly IUsuarioRepositorio _usuarios;
    private readonly IHashSenhaServico _hashSenha;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
    private readonly JwtConfiguracao _jwt;
    private readonly AutenticacaoConfiguracao _autenticacao;

    public AuthService(
        IUsuarioRepositorio usuarios,
        IHashSenhaServico hashSenha,
        IUnidadeDeTrabalho unidadeDeTrabalho,
        JwtConfiguracao jwt,
        AutenticacaoConfiguracao autenticacao)
    {
        _usuarios = usuarios;
        _hashSenha = hashSenha;
        _unidadeDeTrabalho = unidadeDeTrabalho;
        _jwt = jwt;
        _autenticacao = autenticacao;
    }

    public async Task<LoginRespostaDto> CadastrarAsync(CadastroUsuarioDto dto)
    {
        if (!_autenticacao.PermitirCadastroPublico)
            throw new InvalidOperationException(
                "O cadastro de novos usuários está desativado. Peça acesso ao administrador.");

        if (dto.Senha.Length < TamanhoMinimoSenha)
            throw new InvalidOperationException(
                $"A senha deve ter pelo menos {TamanhoMinimoSenha} caracteres.");

        var nome = dto.Nome.Trim();
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _usuarios.NomeExisteAsync(nome))
            throw new InvalidOperationException("Já existe um usuário cadastrado com este nome.");

        if (await _usuarios.ObterPorEmailAsync(email) is not null)
            throw new InvalidOperationException("Já existe um usuário cadastrado com este e-mail.");

        var usuario = new Usuario
        {
            Nome = nome,
            Email = email,
            SenhaHash = _hashSenha.GerarHash(dto.Senha)
        };

        _usuarios.Adicionar(usuario);
        await _unidadeDeTrabalho.SalvarAsync();

        return GerarResposta(usuario);
    }

    public async Task<LoginRespostaDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var usuario = await _usuarios.ObterPorEmailAsync(email);

        if (usuario is null || !usuario.Ativo || !_hashSenha.Verificar(usuario.SenhaHash, dto.Senha))
            throw new UnauthorizedAccessException(MensagemFalhaLogin);

        return GerarResposta(usuario);
    }

    private LoginRespostaDto GerarResposta(Usuario usuario)
    {
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim("sub", usuario.Id.ToString()),
            new Claim("name", usuario.Nome),
            new Claim("email", usuario.Email)
        };
        var expiraEm = DateTime.UtcNow.AddMinutes(_jwt.ExpiracaoMinutos);
        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: expiraEm,
            signingCredentials: credenciais);

        return new LoginRespostaDto(new JwtSecurityTokenHandler().WriteToken(token), expiraEm, usuario.Nome);
    }
}
