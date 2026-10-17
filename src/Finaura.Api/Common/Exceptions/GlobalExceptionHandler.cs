using Finaura.Api.Common.Http;
using Finaura.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Finaura.Api.Common.Exceptions;

internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problemDetails = exception switch
        {
            DomainException domainException => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = ProblemDetailsTitles.ValidationError,
                Detail = domainException.Message,
            },

            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = ProblemDetailsTitles.UnexpectedError,
            },
        };

        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        if (exception is DomainException)
        {
            GlobalExceptionHandlerLog.LogDomainValidationError(logger, exception, httpContext.TraceIdentifier);
        }
        else
        {
            GlobalExceptionHandlerLog.LogUnhandledException(logger, exception, httpContext.TraceIdentifier);
        }

        httpContext.Response.StatusCode = problemDetails.Status!.Value;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
