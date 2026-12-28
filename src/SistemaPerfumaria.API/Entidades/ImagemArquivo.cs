using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Entidades;

/// <summary>
/// Foto de um produto ou de uma marca, guardada no banco já reduzida pelo navegador.
/// Fica em tabela própria para as listas de produtos e marcas não carregarem os bytes.
/// </summary>
public class ImagemArquivo : EntidadeBase
{
    public TipoImagem Tipo { get; set; }

    /// <summary>Id do produto ou da marca, conforme o Tipo.</summary>
    public int RegistroId { get; set; }

    public string TipoConteudo { get; set; } = string.Empty;
    public byte[] Dados { get; set; } = Array.Empty<byte>();
    public DateTime AtualizadaEm { get; set; } = DateTime.UtcNow;
}
