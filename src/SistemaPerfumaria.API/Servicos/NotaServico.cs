using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Servicos;

public class NotaServico : INotaServico
{
    private readonly INotaRepositorio _notas;
    private readonly IClienteRepositorio _clientes;
    private readonly IUsuarioAtual _usuarioAtual;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public NotaServico(
        INotaRepositorio notas,
        IClienteRepositorio clientes,
        IUsuarioAtual usuarioAtual,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _notas = notas;
        _clientes = clientes;
        _usuarioAtual = usuarioAtual;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task<IReadOnlyList<NotaDto>> ListarAsync(int? clienteId)
    {
        var usuarioId = ObterUsuarioId();
        var notas = await _notas.ListarAsync(usuarioId, clienteId);
        return notas.Select(ParaDto).ToList();
    }

    public async Task<NotaDto> CriarAsync(NotaCriarDto dto)
    {
        var usuarioId = ObterUsuarioId();
        var topico = Normalizar(dto.Topico);
        var texto = Normalizar(dto.Texto);

        if (topico is null && texto is null)
            throw new InvalidOperationException("Informe um tópico ou o texto da nota.");

        if (dto.ClienteId.HasValue &&
            await _clientes.ObterPorIdAsync(dto.ClienteId.Value) is null)
            throw new InvalidOperationException("O cliente informado não foi encontrado.");

        var nota = new Nota
        {
            Topico = topico,
            Texto = texto,
            ClienteId = dto.ClienteId,
            UsuarioId = usuarioId,
            CriadoEm = DateTime.UtcNow
        };

        _notas.Adicionar(nota);
        await _unidadeDeTrabalho.SalvarAsync();

        // Recarrega o nome do cliente para devolver a representação completa.
        var notaSalva = await _notas.ObterPorIdAsync(nota.Id, usuarioId)
            ?? throw new InvalidOperationException("A nota foi salva, mas não pôde ser recuperada.");
        if (notaSalva.ClienteId.HasValue)
            notaSalva.Cliente = await _clientes.ObterPorIdAsync(notaSalva.ClienteId.Value);
        return ParaDto(notaSalva);
    }

    public async Task<NotaDto> AtualizarAsync(int id, NotaCriarDto dto)
    {
        var usuarioId = ObterUsuarioId();
        var nota = await _notas.ObterPorIdAsync(id, usuarioId)
            ?? throw new InvalidOperationException("Nota não encontrada.");

        var topico = Normalizar(dto.Topico);
        var texto = Normalizar(dto.Texto);
        if (topico is null && texto is null)
            throw new InvalidOperationException("Informe um tópico ou o texto da nota.");

        if (dto.ClienteId.HasValue &&
            await _clientes.ObterPorIdAsync(dto.ClienteId.Value) is null)
            throw new InvalidOperationException("O cliente informado não foi encontrado.");

        nota.Topico = topico;
        nota.Texto = texto;
        nota.ClienteId = dto.ClienteId;
        await _unidadeDeTrabalho.SalvarAsync();

        var notaAtualizada = await _notas.ObterPorIdAsync(id, usuarioId)
            ?? throw new InvalidOperationException("A nota foi atualizada, mas não pôde ser recuperada.");
        if (notaAtualizada.ClienteId.HasValue)
            notaAtualizada.Cliente = await _clientes.ObterPorIdAsync(notaAtualizada.ClienteId.Value);
        return ParaDto(notaAtualizada);
    }

    public async Task ExcluirAsync(int id)
    {
        var usuarioId = ObterUsuarioId();
        var nota = await _notas.ObterPorIdAsync(id, usuarioId)
            ?? throw new InvalidOperationException("Nota não encontrada.");

        _notas.Remover(nota);
        await _unidadeDeTrabalho.SalvarAsync();
    }

    private int ObterUsuarioId() => _usuarioAtual.Id
        ?? throw new UnauthorizedAccessException("Usuário não identificado.");

    private static string? Normalizar(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

    private static NotaDto ParaDto(Nota nota) =>
        new(nota.Id, nota.Topico, nota.Texto, nota.ClienteId, nota.Cliente?.Nome, nota.CriadoEm);
}
