using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MarcasController : ControllerBase
{
    private readonly IMarcaServico _servico;

    public MarcasController(IMarcaServico servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MarcaDto>>> Listar() =>
        Ok(await _servico.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MarcaDto>> ObterPorId(int id) =>
        Ok(await _servico.ObterPorIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<MarcaDto>> Criar(MarcaSalvarDto dto)
    {
        var marca = await _servico.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = marca.Id }, marca);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MarcaDto>> Atualizar(int id, MarcaSalvarDto dto) =>
        Ok(await _servico.AtualizarAsync(id, dto));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await _servico.ExcluirAsync(id);
        return NoContent();
    }
}
