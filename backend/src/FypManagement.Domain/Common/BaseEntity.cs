namespace FypManagement.Domain.Common;

/// <summary>
/// Base class for domain entities using UUIDv7 primary keys per SRS v1.1 §6.5.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; protected init; } = Guid.CreateVersion7();
}
