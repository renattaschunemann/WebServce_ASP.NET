using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EcoTrack.Esg.Api.Exceptions;

public class ResourceNotFoundException : Exception
{
    public ResourceNotFoundException(string message) : base(message) { }
}

public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }
}

public class UnauthorizedDomainException : Exception
{
    public UnauthorizedDomainException(string message) : base(message) { }
}

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Exceção capturada pelo GlobalExceptionHandler: {Message}", exception.Message);

        var (statusCode, title, typeUri) = exception switch
        {
            ResourceNotFoundException => (StatusCodes.Status404NotFound, "Recurso não encontrado", "https://ecotrack.fiap.com.br/errors/not-found"),
            BusinessRuleException => (StatusCodes.Status422UnprocessableEntity, "Violação de Regra de Negócio", "https://ecotrack.fiap.com.br/errors/business-rule"),
            UnauthorizedDomainException => (StatusCodes.Status401Unauthorized, "Falha de Autenticação", "https://ecotrack.fiap.com.br/errors/unauthorized"),
            _ => (StatusCodes.Status500InternalServerError, "Erro Interno no Servidor", "https://ecotrack.fiap.com.br/errors/internal-server-error")
        };

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = exception.Message,
            Type = typeUri,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["timestamp"] = DateTime.UtcNow;

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}

