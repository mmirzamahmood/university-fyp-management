namespace FypManagement.Application.Common;

public sealed class NotFoundException(string message = "The requested resource was not found.")
    : Exception(message);

public sealed class ForbiddenException(string message = "You do not have permission to perform this action.")
    : Exception(message);

public sealed class ConflictException(string message, string errorCode = "conflict")
    : Exception(message)
{
    public string ErrorCode { get; } = errorCode;
}

public sealed class ValidationFailedException(IDictionary<string, string[]> errors, string message = "One or more fields are invalid.")
    : Exception(message)
{
    public IDictionary<string, string[]> Errors { get; } = errors;
}

public sealed class UnauthorizedAccessAppException(string message = "Authentication is required.")
    : Exception(message);
