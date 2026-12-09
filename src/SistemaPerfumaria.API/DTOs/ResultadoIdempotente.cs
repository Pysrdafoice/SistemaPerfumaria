namespace SistemaPerfumaria.API.DTOs;

/// <summary>Criado = false quando a operação já tinha sido registrada antes (mesma chave).</summary>
public record ResultadoIdempotente<T>(T Dados, bool Criado);
