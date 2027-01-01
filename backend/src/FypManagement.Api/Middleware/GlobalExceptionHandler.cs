using FypManagement.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FypManagement.Api.Middleware;

/// <summary>
/// Converts unhandled exceptions into RFC 9457 Problem Details responses with traceId (SRS v1.1 §6.4, §8.3).
/// </summary>
public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IHostEnvironment environment) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var traceId = httpContext.TraceIdentifier;

        var problemDetails = exception switch
        {
            DomainException domainException => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.21",
                Title = "Business rule violation",
                Status = StatusCodes.Status422UnprocessableEntity,
                Detail = domainException.Message,
                Extensions =
                {
                    ["errorCode"] = domainException.ErrorCode,
                    ["traceId"] = traceId
                }
            },
            _ => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.6.1",
                Title = "An unexpected error occurred.",
                Status = StatusCodes.Status500InternalServerError,
                Detail = environment.IsDevelopment()
                    ? exception.Message
                    : "The server encountered an unexpected error. Reference the traceId when reporting this issue.",
                Extensions =
                {
                    ["traceId"] = traceId
                }
            }
        };

        if (problemDetails.Status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception for traceId {TraceId}", traceId);
        }
        else
        {
            logger.LogWarning("Domain rule violation ({TraceId}): {Message}", traceId, exception.Message);
        }

        httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
        httpContext.Response.ContentType = "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}
