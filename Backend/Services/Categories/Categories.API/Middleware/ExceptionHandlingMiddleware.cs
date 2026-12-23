using Categories.Application.Exceptions;
using FluentValidation;
using Categories.Application.Responses;

namespace Categories.API.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // O cliente encerrou a requisição.
        }
        catch (Exception exception) when (!context.Response.HasStarted)
        {
            var (statusCode, errors) = exception switch
            {
                ValidationException validation => (
                        StatusCodes.Status400BadRequest,
                        validation.Errors
                            .Select(x => x.ErrorMessage)
                            .Distinct()
                            .ToList()),

                KeyNotFoundException => (
                    StatusCodes.Status404NotFound,
                    new List<string> { exception.Message }),

                ConflictException => (StatusCodes.Status409Conflict, new List<string> { exception.Message }),

                HttpRequestException => (
                    StatusCodes.Status503ServiceUnavailable,
                    new List<string> { "Serviço de transações indisponível." }),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    new List<string> { "Ocorreu um erro interno." })
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
                logger.LogError(exception, "Erro na requisição {TraceIdentifier}", context.TraceIdentifier);

            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(new GenericNoDataResponse { Errors = errors }, context.RequestAborted);
        }
    }
}