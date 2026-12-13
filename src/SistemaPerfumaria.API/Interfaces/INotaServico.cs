using SistemaPerfumaria.API.DTOs;

namespace SistemaPerfumaria.API.Interfaces;

public interface INotaServico
{
    Task<IReadOnlyList<NotaDto>> ListarAsync(int? clienteId);
    Task<NotaDto> CriarAsync(NotaCriarDto dto);
    Task<NotaDto> AtualizarAsync(int id, NotaCriarDto dto);
    Task ExcluirAsync(int id);
}
