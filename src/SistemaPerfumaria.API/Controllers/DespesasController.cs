using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.Aplicacao.DTOs;
using SistemaPerfumaria.Aplicacao.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DespesasController : ControllerBase
{
    private readonly IDespesaServico _servico;

    public DespesasController(IDespesaServico servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DespesaDto>>> Listar(
        [FromQuery] DateOnly? de,
        [FromQuery] DateOnly? ate,
        [FromQuery] string? busca,
        [FromQuery] int? limite) =>
        Ok(await _servico.ListarAsync(de, ate, busca, limite));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DespesaDto>> ObterPorId(int id) =>
        Ok(await _servico.ObterPorIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<DespesaDto>> Criar(DespesaSalvarDto dto)
    {
        var despesa = await _servico.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = despesa.Id }, despesa);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DespesaDto>> Atualizar(int id, DespesaSalvarDto dto) =>
        Ok(await _servico.AtualizarAsync(id, dto));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await _servico.ExcluirAsync(id);
        return NoContent();
    }
}
