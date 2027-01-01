using Microsoft.AspNetCore.Antiforgery;

namespace FypManagement.Api.Middleware;

/// <summary>
/// Protects cookie-authenticated state-changing endpoints against CSRF attacks (SRS v1.1 §6.5, §10.1).
/// </summary>
public sealed class CsrfProtectionMiddleware(RequestDelegate next, IAntiforgery antiforgery)
{
    public const string CookieName = "XSRF-TOKEN";
    public const string HeaderName = "X-XSRF-TOKEN";

    private static readonly HashSet<string> UnsafeMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        HttpMethods.Post, HttpMethods.Put, HttpMethods.Patch, HttpMethods.Delete
    };

    private static readonly HashSet<string> ExemptPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/api/v1/auth/login",
        "/api/v1/auth/forgot-password",
        "/api/v1/auth/reset-password",
        "/api/v1/auth/csrf-token"
    };

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.User.Identity?.IsAuthenticated == true
            && UnsafeMethods.Contains(context.Request.Method)
            && context.Request.Path.StartsWithSegments("/api")
            && !ExemptPaths.Contains(context.Request.Path.Value ?? string.Empty))
        {
            try
            {
                await antiforgery.ValidateRequestAsync(context);
            }
            catch (AntiforgeryValidationException)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Response.ContentType = "application/problem+json";
                await context.Response.WriteAsJsonAsync(new
                {
                    type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                    title = "CSRF validation failed",
                    status = 400,
                    detail = "A valid X-XSRF-TOKEN header is required for state-changing requests.",
                    traceId = context.TraceIdentifier
                });
                return;
            }
        }

        await next(context);
    }
}
