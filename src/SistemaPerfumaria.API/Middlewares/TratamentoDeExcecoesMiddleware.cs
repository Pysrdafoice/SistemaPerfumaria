using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.Dominio.Excecoes;

namespace SistemaPerfumaria.API.Middlewares;

public class TratamentoDeExcecoesMiddleware
{
    private readonly RequestDelegate _proximo;
    private readonly ILogger<TratamentoDeExcecoesMiddleware> _logger;

    public TratamentoDeExcecoesMiddleware(
        RequestDelegate proximo,
        ILogger<TratamentoDeExcecoesMiddleware> logger)
    {
        _proximo = proximo;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await _proximo(contexto);
        }
        catch (Exception ex)
        {
            var (status, titulo, detalhe) = ex switch
            {
                ExcecaoNaoAutorizada => (StatusCodes.Status401Unauthorized, "Não autorizado", ex.Message),
                ExcecaoNaoEncontrada => (StatusCodes.Status404NotFound, "Não encontrado", ex.Message),
                ExcecaoConflito => (StatusCodes.Status409Conflict, "Conflito", ex.Message),
                ExcecaoRegraDeNegocio => (StatusCodes.Status400BadRequest, "Regra de negócio", ex.Message),
                _ => (StatusCodes.Status500InternalServerError, "Erro interno",
                      "Ocorreu um erro inesperado. Tente novamente mais tarde.")
            };

            if (status == StatusCodes.Status500InternalServerError)
                _logger.LogError(ex, "Erro não tratado na requisição {Metodo} {Caminho}",
                    contexto.Request.Method, contexto.Request.Path);

            var problema = new ProblemDetails
            {
                Status = status,
                Title = titulo,
                Detail = detalhe
            };

            contexto.Response.StatusCode = status;
            await contexto.Response.WriteAsJsonAsync(problema);
        }
    }
}
