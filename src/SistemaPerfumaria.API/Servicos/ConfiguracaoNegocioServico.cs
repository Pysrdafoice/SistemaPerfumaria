using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Regras;

namespace SistemaPerfumaria.API.Servicos;

public class ConfiguracaoNegocioServico : IConfiguracaoNegocioServico
{
    private readonly IConfiguracaoNegocioRepositorio _repositorio;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public ConfiguracaoNegocioServico(
        IConfiguracaoNegocioRepositorio repositorio,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _repositorio = repositorio;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task<ConfiguracaoNegocioDto?> ObterAsync()
    {
        var configuracao = await _repositorio.ObterAsync();
        return configuracao is null ? null : ParaDto(configuracao);
    }

    public async Task<ConfiguracaoNegocioDto> AtualizarAsync(ConfiguracaoNegocioAtualizarDto dto)
    {
        var configuracao = await _repositorio.ObterAsync();

        if (configuracao is null)
        {
            configuracao = new ConfiguracaoNegocio();
            _repositorio.Adicionar(configuracao);
        }

        configuracao.NomeEstabelecimento = dto.NomeEstabelecimento.Trim();
        configuracao.NomeResponsavel = Normalizar(dto.NomeResponsavel);
        configuracao.Telefone = TelefoneBrasil.Normalizar(dto.Telefone);
        configuracao.Email = Normalizar(dto.Email)?.ToLowerInvariant();
        configuracao.Endereco = Normalizar(dto.Endereco);

        await _unidadeDeTrabalho.SalvarAsync();
        return ParaDto(configuracao);
    }

    private static string? Normalizar(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

    private static ConfiguracaoNegocioDto ParaDto(ConfiguracaoNegocio c) =>
        new(c.Id, c.NomeEstabelecimento, c.NomeResponsavel, c.Telefone, c.Email, c.Endereco);
}
