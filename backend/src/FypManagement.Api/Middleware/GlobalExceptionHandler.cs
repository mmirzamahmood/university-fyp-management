using FypManagement.Application.Common;
using FypManagement.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FypManagement.Api.Middleware;

/// <summary>
/// Converts domain, application, concurrency, and unhandled exceptions into RFC 9457 Problem Details (SRS v1.1 §6.4, §8.3).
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
            ValidationFailedException validation => CreateValidationProblem(validation, traceId),
            UnauthorizedAccessAppException unauth => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.2",
                Title = "Unauthorized",
                Status = StatusCodes.Status401Unauthorized,
                Detail = unauth.Message,
                Extensions = { ["traceId"] = traceId }
            },
            ForbiddenException forbidden => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.4",
                Title = "Forbidden",
                Status = StatusCodes.Status403Forbidden,
                Detail = forbidden.Message,
                Extensions = { ["traceId"] = traceId }
            },
            NotFoundException notFound => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.5",
                Title = "Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = notFound.Message,
                Extensions = { ["traceId"] = traceId }
            },
            ConflictException conflict => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.10",
                Title = "Conflict",
                Status = StatusCodes.Status409Conflict,
                Detail = conflict.Message,
                Extensions = { ["errorCode"] = conflict.ErrorCode, ["traceId"] = traceId }
            },
            DbUpdateConcurrencyException => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.10",
                Title = "Concurrency conflict",
                Status = StatusCodes.Status409Conflict,
                Detail = "This record was modified by another user. Reload and try again.",
                Extensions = { ["errorCode"] = "concurrency_conflict", ["traceId"] = traceId }
            },
            DbUpdateException dbEx when IsUniqueConstraintViolation(dbEx) => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.10",
                Title = "Duplicate record",
                Status = StatusCodes.Status409Conflict,
                Detail = "A record with conflicting unique values already exists (for example, duplicate active group membership in a cycle).",
                Extensions = { ["errorCode"] = "unique_constraint_violation", ["traceId"] = traceId }
            },
            DomainException domainException => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.21",
                Title = "Business rule violation",
                Status = StatusCodes.Status422UnprocessableEntity,
                Detail = domainException.Message,
                Extensions = { ["errorCode"] = domainException.ErrorCode, ["traceId"] = traceId }
            },
            _ => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.6.1",
                Title = "An unexpected error occurred.",
                Status = StatusCodes.Status500InternalServerError,
                Detail = environment.IsDevelopment()
                    ? exception.Message
                    : "The server encountered an unexpected error. Reference the traceId when reporting this issue.",
                Extensions = { ["traceId"] = traceId }
            }
        };

        var status = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
        if (status >= 500)
        {
            logger.LogError(exception, "Unhandled exception for traceId {TraceId}", traceId);
        }
        else
        {
            logger.LogWarning("Handled API exception {Status} ({TraceId}): {Message}", status, traceId, exception.Message);
        }

        httpContext.Response.StatusCode = status;
        httpContext.Response.ContentType = "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }

    private static ProblemDetails CreateValidationProblem(ValidationFailedException validation, string traceId)
    {
        var problem = new ValidationProblemDetails(validation.Errors)
        {
            Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
            Title = "Validation failed",
            Status = StatusCodes.Status400BadRequest,
            Detail = validation.Message
        };
        problem.Extensions["traceId"] = traceId;
        return problem;
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException ex)
    {
        var message = ex.InnerException?.Message ?? ex.Message;
        return message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase)
            || message.Contains("UNIQUE constraint", StringComparison.OrdinalIgnoreCase)
            || message.Contains("UX_", StringComparison.OrdinalIgnoreCase);
    }
}
