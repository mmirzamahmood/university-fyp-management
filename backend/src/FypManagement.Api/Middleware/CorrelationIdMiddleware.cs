using System.Diagnostics;

namespace FypManagement.Api.Middleware;

public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Correlation-Id";
    private const int MaxCorrelationIdLength = 64;

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = ResolveCorrelationId(context);
        context.TraceIdentifier = correlationId;

        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        await next(context);
    }

    private static string ResolveCorrelationId(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue(HeaderName, out var headerValues))
        {
            var candidate = headerValues.FirstOrDefault()?.Trim();
            if (!string.IsNullOrEmpty(candidate)
                && candidate.Length <= MaxCorrelationIdLength
                && candidate.All(c => char.IsLetterOrDigit(c) || c is '-' or '_' or '.'))
            {
                return candidate;
            }
        }

        return Activity.Current?.Id ?? context.TraceIdentifier;
    }
}
