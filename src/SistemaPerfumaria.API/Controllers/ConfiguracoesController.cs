using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ConfiguracoesController : ControllerBase
{
    private readonly IConfiguracaoNegocioServico _servico;

    public ConfiguracoesController(IConfiguracaoNegocioServico servico) => _servico = servico;

    [HttpGet]
    public async Task<ActionResult<ConfiguracaoNegocioDto>> Obter()
    {
        var configuracao = await _servico.ObterAsync();
        return configuracao is null ? NoContent() : Ok(configuracao);
    }

    [HttpPut]
    public async Task<ActionResult<ConfiguracaoNegocioDto>> Atualizar(
        [FromBody] ConfiguracaoNegocioAtualizarDto dto) =>
        Ok(await _servico.AtualizarAsync(dto));
}
