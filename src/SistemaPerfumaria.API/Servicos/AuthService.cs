using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Middlewares;
using SistemaPerfumaria.API.Regras;

namespace SistemaPerfumaria.API.Servicos;

public class AuthService : IAuthService
{
    private const int TamanhoMinimoSenha = 10;
    private const string MensagemFalhaLogin = "E-mail ou senha inválidos.";
    private const string MensagemCodigoInvalido =
        "Código inválido ou expirado. Peça um código novo e tente de novo.";

    private const int MinutosDeValidadeDoCodigo = 15;
    private const int MaximoTentativasPorCodigo = 5;
    private const int MaximoPedidosPorHora = 5;

    private readonly IUsuarioRepositorio _usuarios;
    private readonly IHashSenhaServico _hashSenha;
    private readonly IRecuperacaoSenhaRepositorio _recuperacoes;
    private readonly IEmailServico _email;
    private readonly IVerificacaoEmailServico _verificacao;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
    private readonly JwtConfiguracao _jwt;
    private readonly AutenticacaoConfiguracao _autenticacao;

    public AuthService(
        IUsuarioRepositorio usuarios,
        IHashSenhaServico hashSenha,
        IRecuperacaoSenhaRepositorio recuperacoes,
        IEmailServico email,
        IVerificacaoEmailServico verificacao,
        IUnidadeDeTrabalho unidadeDeTrabalho,
        JwtConfiguracao jwt,
        AutenticacaoConfiguracao autenticacao)
    {
        _usuarios = usuarios;
        _hashSenha = hashSenha;
        _recuperacoes = recuperacoes;
        _email = email;
        _verificacao = verificacao;
        _unidadeDeTrabalho = unidadeDeTrabalho;
        _jwt = jwt;
        _autenticacao = autenticacao;
    }

    public async Task<CadastroRespostaDto> CadastrarAsync(CadastroUsuarioDto dto)
    {
        if (!_autenticacao.PermitirCadastroPublico)
            throw new InvalidOperationException(
                "O cadastro de novos usuários está desativado. Peça acesso ao administrador.");

        if (!dto.AceitouPolitica)
            throw new InvalidOperationException(
                "Para criar a conta, é necessário ler e aceitar a Política de Privacidade.");

        if (dto.VersaoPolitica != PoliticaPrivacidade.VersaoAtual)
            throw new InvalidOperationException(
                "A Política de Privacidade foi atualizada. Recarregue a página e leia a nova versão antes de aceitar.");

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
            SenhaHash = _hashSenha.GerarHash(dto.Senha),
            AceitouPoliticaEm = DateTime.UtcNow,
            VersaoPoliticaAceita = PoliticaPrivacidade.VersaoAtual
        };

        _usuarios.Adicionar(usuario);
        await _unidadeDeTrabalho.SalvarAsync();

        // A conta já está gravada: se o e-mail não sair, basta pedir o reenvio.
        return new CadastroRespostaDto(usuario.Email, await _verificacao.EnviarParaContaNovaAsync(usuario));
    }

    public async Task<LoginRespostaDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var usuario = await _usuarios.ObterPorEmailAsync(email);

        // A senha é conferida sempre: responder mais rápido revelaria que o e-mail não tem conta.
        var senhaConfere = _hashSenha.Verificar(usuario?.SenhaHash, dto.Senha);
        if (usuario is null || !usuario.Ativo || !senhaConfere)
            throw new UnauthorizedAccessException(MensagemFalhaLogin);

        // Só depois da senha certa: antes disso, a resposta revelaria que o e-mail tem conta.
        if (!usuario.EmailVerificado)
            throw new ErroComCodigoException(
                StatusCodes.Status403Forbidden, CodigosDeErro.EmailNaoVerificado,
                "Confirme seu e-mail antes de entrar. Use o link que enviamos ou peça um novo.");

        return GerarResposta(usuario);
    }

    public async Task SolicitarRecuperacaoSenhaAsync(EsqueciSenhaDto dto)
    {
        var usuario = await _usuarios.ObterPorEmailAsync(dto.Email.Trim().ToLowerInvariant());

        // Sem e-mail cadastrado (ou conta desativada) não há nada a fazer, e a resposta é igual.
        if (usuario is null || !usuario.Ativo)
            return;

        var agora = DateTime.UtcNow;

        // Limite de pedidos por hora: impede encher a caixa de e-mail de alguém.
        if (await _recuperacoes.ContarDesdeAsync(usuario.Id, agora.AddHours(-1)) >= MaximoPedidosPorHora)
            return;

        // Só o código mais novo vale.
        foreach (var antiga in await _recuperacoes.ListarAtivasAsync(usuario.Id, agora))
            antiga.UsadoEm = agora;

        var codigo = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

        _recuperacoes.Adicionar(new RecuperacaoSenha
        {
            UsuarioId = usuario.Id,
            CodigoHash = CalcularHashDoCodigo(usuario.Id, codigo),
            ExpiraEmUtc = agora.AddMinutes(MinutosDeValidadeDoCodigo)
        });
        await _unidadeDeTrabalho.SalvarAsync();

        // Não espera o envio: a demora revelaria que o e-mail tem conta. As falhas ficam no log.
        _ = _email.EnviarAsync(
            usuario.Email,
            "Seu código para criar uma nova senha",
            $"Olá, {usuario.Nome}!\n\n" +
            $"Seu código para criar uma nova senha na Minha Perfumaria é: {codigo}\n\n" +
            $"Ele vale por {MinutosDeValidadeDoCodigo} minutos e só pode ser usado uma vez.\n" +
            "Se não foi você quem pediu, ignore este e-mail: sua senha continua a mesma.");
    }

    public async Task RedefinirSenhaAsync(RedefinirSenhaDto dto)
    {
        if (dto.NovaSenha.Length < TamanhoMinimoSenha)
            throw new InvalidOperationException(
                $"A senha deve ter pelo menos {TamanhoMinimoSenha} caracteres.");

        var usuario = await _usuarios.ObterPorEmailAsync(dto.Email.Trim().ToLowerInvariant());
        if (usuario is null || !usuario.Ativo)
            throw new InvalidOperationException(MensagemCodigoInvalido);

        var agora = DateTime.UtcNow;
        var ativas = await _recuperacoes.ListarAtivasAsync(usuario.Id, agora);
        var recuperacao = ativas.FirstOrDefault();
        if (recuperacao is null)
            throw new InvalidOperationException(MensagemCodigoInvalido);

        var hashInformado = CalcularHashDoCodigo(usuario.Id, dto.Codigo);
        var confere = CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(hashInformado),
            Encoding.ASCII.GetBytes(recuperacao.CodigoHash));

        if (!confere)
        {
            recuperacao.Tentativas++;
            if (recuperacao.Tentativas >= MaximoTentativasPorCodigo)
                recuperacao.UsadoEm = agora;
            await _unidadeDeTrabalho.SalvarAsync();
            throw new InvalidOperationException(MensagemCodigoInvalido);
        }

        usuario.SenhaHash = _hashSenha.GerarHash(dto.NovaSenha);
        foreach (var item in ativas)
            item.UsadoEm = agora;
        await _unidadeDeTrabalho.SalvarAsync();
    }

    public async Task AceitarPoliticaAsync(int usuarioId, string versaoPolitica)
    {
        if (versaoPolitica != PoliticaPrivacidade.VersaoAtual)
            throw new InvalidOperationException(
                "A Política de Privacidade foi atualizada. Recarregue a página e leia a nova versão antes de aceitar.");

        var usuario = await _usuarios.ObterPorIdAsync(usuarioId)
            ?? throw new UnauthorizedAccessException("Usuário não encontrado.");

        usuario.AceitouPoliticaEm = DateTime.UtcNow;
        usuario.VersaoPoliticaAceita = PoliticaPrivacidade.VersaoAtual;
        await _unidadeDeTrabalho.SalvarAsync();
    }

    /// <summary>Resumo do código com a chave do servidor: o banco sozinho não permite descobrir o código.</summary>
    private string CalcularHashDoCodigo(int usuarioId, string codigo)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_jwt.Key));
        return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes($"recuperacao:{usuarioId}:{codigo}")));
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

        var politicaPendente = usuario.VersaoPoliticaAceita != PoliticaPrivacidade.VersaoAtual;

        return new LoginRespostaDto(
            new JwtSecurityTokenHandler().WriteToken(token), expiraEm, usuario.Nome, politicaPendente);
    }
}
