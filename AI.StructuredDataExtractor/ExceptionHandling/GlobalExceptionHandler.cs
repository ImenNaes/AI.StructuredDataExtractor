using AI.StructuredDataExtractor.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AI.StructuredDataExtractor.Api.ExceptionHandling;
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = exception switch
        {
            InvoiceDataNotFoundException => (
                StatusCodes.Status422UnprocessableEntity,
                "Document non exploitable",
                exception.Message),

            _ => (
                StatusCodes.Status500InternalServerError,
                "Erreur interne",
                "Une erreur inattendue s'est produite.")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Erreur lors du traitement de {Path}", httpContext.Request.Path);

        httpContext.Response.StatusCode = statusCode;
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}