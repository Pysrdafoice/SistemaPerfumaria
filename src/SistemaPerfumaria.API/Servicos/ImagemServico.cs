using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Servicos;

public class ImagemServico : IImagemServico
{
    public const int TamanhoMaximoBytes = 1_500_000;

    private readonly IImagemRepositorio _imagens;
    private readonly IProdutoRepositorio _produtos;
    private readonly IMarcaRepositorio _marcas;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public ImagemServico(
        IImagemRepositorio imagens,
        IProdutoRepositorio produtos,
        IMarcaRepositorio marcas,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _imagens = imagens;
        _produtos = produtos;
        _marcas = marcas;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task<ImagemConteudo?> ObterAsync(TipoImagem tipo, int registroId)
    {
        var imagem = await _imagens.ObterAsync(tipo, registroId);
        return imagem is null
            ? null
            : new ImagemConteudo(imagem.Dados, imagem.TipoConteudo, imagem.AtualizadaEm);
    }

    public async Task<long> SalvarAsync(TipoImagem tipo, int registroId, byte[] dados)
    {
        if (dados.Length == 0)
            throw new InvalidOperationException("Escolha uma imagem para enviar.");

        if (dados.Length > TamanhoMaximoBytes)
            throw new InvalidOperationException("A imagem é grande demais. O limite é de 1,5 MB.");

        var tipoConteudo = DetectarTipoConteudo(dados)
            ?? throw new InvalidOperationException("Envie uma imagem JPG, PNG ou WebP.");

        var agora = DateTime.UtcNow;
        var dono = await ObterDonoAsync(tipo, registroId);

        var imagem = await _imagens.ObterAsync(tipo, registroId);
        if (imagem is null)
        {
            imagem = new ImagemArquivo
            {
                Tipo = tipo,
                ProdutoId = tipo == TipoImagem.Produto ? registroId : null,
                MarcaId = tipo == TipoImagem.Marca ? registroId : null
            };
            _imagens.Adicionar(imagem);
        }

        imagem.TipoConteudo = tipoConteudo;
        imagem.Dados = dados;
        imagem.AtualizadaEm = agora;
        dono(agora);

        await _unidadeDeTrabalho.SalvarAsync();
        return agora.Ticks;
    }

    public async Task RemoverAsync(TipoImagem tipo, int registroId)
    {
        var dono = await ObterDonoAsync(tipo, registroId);
        var imagem = await _imagens.ObterAsync(tipo, registroId);

        if (imagem is not null)
            _imagens.Remover(imagem);

        dono(null);
        await _unidadeDeTrabalho.SalvarAsync();
    }

    // Devolve a ação que marca a versão da imagem no produto ou na marca (nulo = sem imagem).
    private async Task<Action<DateTime?>> ObterDonoAsync(TipoImagem tipo, int registroId)
    {
        if (tipo == TipoImagem.Produto)
        {
            var produto = await _produtos.ObterPorIdAsync(registroId)
                ?? throw new KeyNotFoundException($"Produto {registroId} não encontrado.");
            return momento => produto.ImagemAtualizadaEm = momento;
        }

        var marca = await _marcas.ObterPorIdAsync(registroId)
            ?? throw new KeyNotFoundException($"Marca {registroId} não encontrada.");
        return momento => marca.ImagemAtualizadaEm = momento;
    }

    // Confere os primeiros bytes do arquivo: o tipo enviado pelo navegador não é confiável.
    private static string? DetectarTipoConteudo(byte[] dados)
    {
        if (dados.Length >= 3 && dados[0] == 0xFF && dados[1] == 0xD8 && dados[2] == 0xFF)
            return "image/jpeg";

        if (dados.Length >= 8
            && dados[0] == 0x89 && dados[1] == 0x50 && dados[2] == 0x4E && dados[3] == 0x47
            && dados[4] == 0x0D && dados[5] == 0x0A && dados[6] == 0x1A && dados[7] == 0x0A)
            return "image/png";

        if (dados.Length >= 12
            && dados[0] == 0x52 && dados[1] == 0x49 && dados[2] == 0x46 && dados[3] == 0x46
            && dados[8] == 0x57 && dados[9] == 0x45 && dados[10] == 0x42 && dados[11] == 0x50)
            return "image/webp";

        return null;
    }
}
