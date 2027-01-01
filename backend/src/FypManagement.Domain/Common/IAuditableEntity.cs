namespace FypManagement.Domain.Common;

/// <summary>
/// Contract for mutable entities tracking UTC creation and modification metadata.
/// </summary>
public interface IAuditableEntity
{
    DateTimeOffset CreatedAtUtc { get; set; }

    Guid? CreatedBy { get; set; }

    DateTimeOffset? UpdatedAtUtc { get; set; }

    Guid? UpdatedBy { get; set; }
}
