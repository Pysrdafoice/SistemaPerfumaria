using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Mapeamentos;
using SistemaPerfumaria.API.Middlewares;

namespace SistemaPerfumaria.API.Servicos;

public class ConfiguracaoNotificacaoServico : IConfiguracaoNotificacaoServico
{
    private readonly IConfiguracaoNotificacaoRepositorio _configuracoes;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
    private readonly TimeProvider _relogio;

    public ConfiguracaoNotificacaoServico(
        IConfiguracaoNotificacaoRepositorio configuracoes,
        IUnidadeDeTrabalho unidadeDeTrabalho,
        TimeProvider relogio)
    {
        _configuracoes = configuracoes;
        _unidadeDeTrabalho = unidadeDeTrabalho;
        _relogio = relogio;
    }

    public async Task<ConfiguracaoNotificacaoDto> ObterAsync(CancellationToken cancelamento = default) =>
        (await ObterOuCriarAsync(cancelamento)).ParaDto();

    public Task<ConfiguracaoNotificacaoDto> AtualizarAsync(
        ConfiguracaoNotificacaoAtualizarDto dto, CancellationToken cancelamento = default)
    {
        ValidarAntecedencia(dto.DiasAntecedenciaBoletos);
        ValidarAntecedencia(dto.DiasAntecedenciaContasReceber);
        return GravarAsync(dto.ParaEntidade(), cancelamento);
    }

    public Task<ConfiguracaoNotificacaoDto> RestaurarPadraoAsync(CancellationToken cancelamento = default) =>
        GravarAsync(new ConfiguracaoNotificacao(), cancelamento);

    private async Task<ConfiguracaoNotificacaoDto> GravarAsync(
        ConfiguracaoNotificacao novas, CancellationToken cancelamento)
    {
        var configuracao = await ObterOuCriarAsync(cancelamento);
        configuracao.CopiarPreferencias(novas);
        configuracao.AtualizadoEm = _relogio.GetUtcNow().UtcDateTime;

        await _unidadeDeTrabalho.SalvarAsync(cancelamento);
        return configuracao.ParaDto();
    }

    private async Task<ConfiguracaoNotificacao> ObterOuCriarAsync(CancellationToken cancelamento)
    {
        var existente = await _configuracoes.ObterAsync(cancelamento);
        if (existente is not null)
            return existente;

        var agora = _relogio.GetUtcNow().UtcDateTime;
        var nova = new ConfiguracaoNotificacao { CriadoEm = agora, AtualizadoEm = agora };
        _configuracoes.Adicionar(nova);

        try
        {
            await _unidadeDeTrabalho.SalvarAsync(cancelamento);
            return nova;
        }
        catch (ConflitoDeDadosException)
        {
            // Outra aba criou a configuração entre a consulta e a gravação.
            _configuracoes.Descartar(nova);
            existente = await _configuracoes.ObterAsync(cancelamento);
            if (existente is not null)
                return existente;

            throw;
        }
    }

    private static void ValidarAntecedencia(int? dias)
    {
        if (dias is not (>= ConfiguracaoNotificacao.AntecedenciaMinima and <= ConfiguracaoNotificacao.AntecedenciaMaxima))
            throw new InvalidOperationException(
                $"A antecedência deve ficar entre {ConfiguracaoNotificacao.AntecedenciaMinima} e {ConfiguracaoNotificacao.AntecedenciaMaxima} dias.");
    }
}
