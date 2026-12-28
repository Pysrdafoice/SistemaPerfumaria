using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

public interface IImagemRepositorio
{
    Task<ImagemArquivo?> ObterAsync(TipoImagem tipo, int registroId);
    void Adicionar(ImagemArquivo imagem);
    void Remover(ImagemArquivo imagem);
}
