using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Interfaces;

public record ImagemConteudo(byte[] Dados, string TipoConteudo, DateTime AtualizadaEm);

public interface IImagemServico
{
    Task<ImagemConteudo?> ObterAsync(TipoImagem tipo, int registroId);

    /// <summary>Guarda a foto (JPG, PNG ou WebP, até 1,5 MB) e devolve o carimbo da versão.</summary>
    Task<long> SalvarAsync(TipoImagem tipo, int registroId, byte[] dados);

    Task RemoverAsync(TipoImagem tipo, int registroId);
}
