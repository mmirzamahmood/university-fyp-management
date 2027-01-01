namespace FypManagement.Application.Common;

/// <summary>
/// Abstraction over system UTC time to keep domain and application logic testable.
/// </summary>
public interface ISystemClock
{
    DateTimeOffset UtcNow { get; }
}
