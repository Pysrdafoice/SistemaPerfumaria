using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaServico _servico;

    public CategoriasController(ICategoriaServico servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoriaDto>>> Listar() =>
        Ok(await _servico.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaDto>> ObterPorId(int id) =>
        Ok(await _servico.ObterPorIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<CategoriaDto>> Criar(CategoriaSalvarDto dto)
    {
        var categoria = await _servico.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = categoria.Id }, categoria);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CategoriaDto>> Atualizar(int id, CategoriaSalvarDto dto) =>
        Ok(await _servico.AtualizarAsync(id, dto));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await _servico.ExcluirAsync(id);
        return NoContent();
    }
}
