using Microsoft.AspNetCore.Mvc;
using MiniCrm.Api.Exceptions;

namespace MiniCrm.Api.Middleware;

public class TratamentoDeErrosMiddleware
{
    private readonly RequestDelegate _proximo;
    private readonly ILogger<TratamentoDeErrosMiddleware> _logger;

    public TratamentoDeErrosMiddleware(RequestDelegate proximo, ILogger<TratamentoDeErrosMiddleware> logger)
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
        catch (RecursoNaoEncontradoException ex)
        {
            await ResponderAsync(contexto, StatusCodes.Status404NotFound, "Recurso não encontrado.", ex.Message);
        }
        catch (ConflitoException ex)
        {
            await ResponderAsync(contexto, StatusCodes.Status409Conflict, "Conflito com os dados existentes.", ex.Message);
        }
        catch (RegraDeNegocioException ex)
        {
            await ResponderAsync(contexto, StatusCodes.Status422UnprocessableEntity, "Regra de negócio não atendida.", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado ao processar {Metodo} {Caminho}.", contexto.Request.Method, contexto.Request.Path);
            await ResponderAsync(contexto, StatusCodes.Status500InternalServerError, "Erro interno.", "Ocorreu um erro inesperado. Tente novamente mais tarde.");
        }
    }

    private static Task ResponderAsync(HttpContext contexto, int status, string titulo, string detalhe)
    {
        var problema = new ProblemDetails
        {
            Status = status,
            Title = titulo,
            Detail = detalhe
        };

        contexto.Response.StatusCode = status;
        return contexto.Response.WriteAsJsonAsync(problema, options: null, contentType: "application/problem+json");
    }
}
