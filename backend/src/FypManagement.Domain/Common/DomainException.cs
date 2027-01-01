namespace FypManagement.Domain.Common;

/// <summary>
/// Exception thrown when a domain invariant or lifecycle transition rule is violated.
/// </summary>
public sealed class DomainException : Exception
{
    public DomainException(string message, string errorCode = "domain_rule_violation")
        : base(message)
    {
        ErrorCode = errorCode;
    }

    public DomainException(string message, Exception innerException, string errorCode = "domain_rule_violation")
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }

    public string ErrorCode { get; }
}
