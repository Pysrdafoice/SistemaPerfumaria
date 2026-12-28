using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Servicos;

namespace SistemaPerfumaria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImagensController : ControllerBase
{
    private readonly IImagemServico _servico;

    public ImagensController(IImagemServico servico)
    {
        _servico = servico;
    }

    // Aberta de propósito: a tag de imagem do navegador não envia o token de login.
    // As fotos de produtos e marcas não têm dados pessoais, e o endereço leva o número da versão.
    [AllowAnonymous]
    [HttpGet("{tipo}/{id:int}")]
    public async Task<IActionResult> Obter(string tipo, int id)
    {
        if (!TentarLerTipo(tipo, out var tipoImagem))
            return NotFound();

        var imagem = await _servico.ObterAsync(tipoImagem, id);
        if (imagem is null)
            return NotFound();

        Response.Headers.CacheControl = "public, max-age=31536000, immutable";
        return File(imagem.Dados, imagem.TipoConteudo);
    }

    [Authorize]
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

    [Authorize]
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
