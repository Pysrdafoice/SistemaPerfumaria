using Microsoft.EntityFrameworkCore;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.Infraestrutura.Dados;

namespace SistemaPerfumaria.API.Repositorio;

public class ImagemRepositorio : IImagemRepositorio
{
    private readonly AppDbContext _contexto;

    public ImagemRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<ImagemArquivo?> ObterAsync(TipoImagem tipo, int registroId) =>
        await _contexto.Imagens.FirstOrDefaultAsync(i =>
            i.Tipo == tipo && (tipo == TipoImagem.Produto ? i.ProdutoId : i.MarcaId) == registroId);

    public void Adicionar(ImagemArquivo imagem) => _contexto.Imagens.Add(imagem);

    public void Remover(ImagemArquivo imagem) => _contexto.Imagens.Remove(imagem);
}
