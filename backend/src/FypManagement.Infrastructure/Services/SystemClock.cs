using FypManagement.Application.Common;

namespace FypManagement.Infrastructure.Services;

public sealed class SystemClock : ISystemClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
