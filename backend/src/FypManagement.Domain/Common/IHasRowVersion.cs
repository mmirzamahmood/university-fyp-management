namespace FypManagement.Domain.Common;

/// <summary>
/// Contract for mutable aggregate roots protected by SQL Server rowversion optimistic concurrency.
/// </summary>
public interface IHasRowVersion
{
    byte[] RowVersion { get; set; }
}
