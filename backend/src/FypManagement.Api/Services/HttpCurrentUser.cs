using System.Security.Claims;
using FypManagement.Application.Common;

namespace FypManagement.Api.Services;

public sealed class HttpCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public Guid? UserId
    {
        get
        {
            var raw = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(raw, out var id) ? id : null;
        }
    }

    public string? Email => User?.FindFirstValue(ClaimTypes.Email);

    public IReadOnlyCollection<string> Roles =>
        User?.FindAll(ClaimTypes.Role).Select(c => c.Value).Distinct(StringComparer.Ordinal).ToArray() ?? [];

    public string CorrelationId => httpContextAccessor.HttpContext?.TraceIdentifier ?? string.Empty;

    public bool IsInRole(string role) => User?.IsInRole(role) == true;

    public bool IsInAnyRole(params string[] roles) => roles.Any(IsInRole);
}
