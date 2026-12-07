using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.Aplicacao.DTOs;
using SistemaPerfumaria.Aplicacao.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoServico _servico;

    public ProdutosController(IProdutoServico servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProdutoDto>>> Listar() =>
        Ok(await _servico.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProdutoDto>> ObterPorId(int id) =>
        Ok(await _servico.ObterPorIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<ProdutoDto>> Criar(ProdutoSalvarDto dto)
    {
        var produto = await _servico.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = produto.Id }, produto);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProdutoDto>> Atualizar(int id, ProdutoSalvarDto dto) =>
        Ok(await _servico.AtualizarAsync(id, dto));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await _servico.ExcluirAsync(id);
        return NoContent();
    }
}
