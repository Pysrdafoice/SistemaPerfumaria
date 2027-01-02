using Microsoft.AspNetCore.Mvc;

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
        catch (OperationCanceledException) when (contexto.RequestAborted.IsCancellationRequested)
        {
            // O navegador desistiu da consulta (trocou de filtro ou de tela): não há a quem responder nem erro.
        }
        catch (Exception ex)
        {
            // Só a mensagem escrita por este projeto vai para a tela. O mesmo tipo de erro lançado por uma
            // biblioteca (o Entity Framework, por exemplo) traz nomes internos e é tratado como erro 500.
            var nossa = ex.Source == typeof(TratamentoDeExcecoesMiddleware).Assembly.GetName().Name;

            var (status, titulo, detalhe) = ex switch
            {
                _ when !nossa => (StatusCodes.Status500InternalServerError, "Erro interno",
                      "Ocorreu um erro inesperado. Tente novamente mais tarde."),
                ErroComCodigoException comCodigo => (comCodigo.Status, "Regra de negócio", ex.Message),
                UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Não autorizado", ex.Message),
                KeyNotFoundException => (StatusCodes.Status404NotFound, "Não encontrado", ex.Message),
                InvalidOperationException => (StatusCodes.Status400BadRequest, "Regra de negócio", ex.Message),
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
            if (nossa && ex is ErroComCodigoException { Codigo: var codigo })
                problema.Extensions["codigo"] = codigo;

            contexto.Response.StatusCode = status;
            await contexto.Response.WriteAsJsonAsync(problema);
        }
    }
}
