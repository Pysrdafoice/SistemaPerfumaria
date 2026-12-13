using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class NotasController : ControllerBase
{
    private readonly INotaServico _servico;

    public NotasController(INotaServico servico) => _servico = servico;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NotaDto>>> Listar([FromQuery] int? clienteId) =>
        Ok(await _servico.ListarAsync(clienteId));

    [HttpPost]
    public async Task<ActionResult<NotaDto>> Criar([FromBody] NotaCriarDto dto)
    {
        var nota = await _servico.CriarAsync(dto);
        return CreatedAtAction(nameof(Listar), new { clienteId = nota.ClienteId }, nota);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<NotaDto>> Atualizar(int id, [FromBody] NotaCriarDto dto) =>
        Ok(await _servico.AtualizarAsync(id, dto));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await _servico.ExcluirAsync(id);
        return NoContent();
    }
}
