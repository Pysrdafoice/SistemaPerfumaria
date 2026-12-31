using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Servicos;

namespace SistemaPerfumaria.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ImagensController : ControllerBase
{
    private readonly IImagemServico _servico;

    public ImagensController(IImagemServico servico)
    {
        _servico = servico;
    }

    [HttpGet("{tipo}/{id:int}")]
    public async Task<IActionResult> Obter(string tipo, int id)
    {
        if (!TentarLerTipo(tipo, out var tipoImagem))
            return NotFound();

        var imagem = await _servico.ObterAsync(tipoImagem, id);
        if (imagem is null)
            return NotFound();

        // O navegador pode guardar a foto, mas confere com a API antes de cada uso: assim, se outra
        // pessoa entrar no mesmo computador, recebe 404 em vez da cópia guardada.
        Response.Headers.CacheControl = "private, no-cache";
        Response.Headers.Append(HeaderNames.Vary, HeaderNames.Authorization);
        return File(
            imagem.Dados,
            imagem.TipoConteudo,
            lastModified: null,
            entityTag: new EntityTagHeaderValue($"\"{imagem.AtualizadaEm.Ticks}\""));
    }

    [HttpPut("{tipo}/{id:int}")]
    [RequestSizeLimit(ImagemServico.TamanhoMaximoBytes + 100_000)]
    public async Task<IActionResult> Enviar(string tipo, int id, IFormFile arquivo)
    {
        if (!TentarLerTipo(tipo, out var tipoImagem))
            return NotFound();

        if (arquivo.Length > ImagemServico.TamanhoMaximoBytes)
            throw new InvalidOperationException("A imagem é grande demais. O limite é de 1,5 MB.");

        using var memoria = new MemoryStream();
        await arquivo.CopyToAsync(memoria);

        var versao = await _servico.SalvarAsync(tipoImagem, id, memoria.ToArray());
        return Ok(new { imagemVersao = versao });
    }

    [HttpDelete("{tipo}/{id:int}")]
    public async Task<IActionResult> Remover(string tipo, int id)
    {
        if (!TentarLerTipo(tipo, out var tipoImagem))
            return NotFound();

        await _servico.RemoverAsync(tipoImagem, id);
        return NoContent();
    }

    private static bool TentarLerTipo(string texto, out TipoImagem tipo)
    {
        switch (texto.ToLowerInvariant())
        {
            case "produto":
                tipo = TipoImagem.Produto;
                return true;
            case "marca":
                tipo = TipoImagem.Marca;
                return true;
            default:
                tipo = default;
                return false;
        }
    }
}
