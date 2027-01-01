using System.Security.Cryptography;
using System.Text;
using FypManagement.Domain.Enums;

namespace FypManagement.Application.Common;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    Guid? UserId { get; }
    string? Email { get; }
    IReadOnlyCollection<string> Roles { get; }
    string CorrelationId { get; }

    bool IsInRole(string role);
    bool IsInAnyRole(params string[] roles);
}

public interface IAuditWriter
{
    void Add(
        string action,
        string entityType,
        string entityId,
        AuditOutcome outcome,
        string safeChangeSummary,
        Guid? actorUserId = null);
}

public sealed record StoredFileResult(string StorageKey, long SizeBytes, string Sha256Checksum);

public interface IFileStorageService
{
    Task<StoredFileResult> SaveAsync(
        Stream content,
        string extension,
        CancellationToken cancellationToken = default);

    Task<Stream?> OpenReadAsync(
        string storageKey,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default);
}

public interface INotificationSender
{
    Task SendAsync(
        string recipientEmail,
        string subject,
        string body,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Validates uploaded file extension, MIME type, size, and magic bytes (SRS v1.1 FR-DOC-02, §10.2).
/// </summary>
public static class FileSignatureValidator
{
    private static readonly HashSet<string> BlockedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".html", ".htm", ".svg", ".js", ".mjs", ".cjs", ".exe", ".dll", ".bat", ".cmd", ".ps1", ".sh", ".php", ".asp", ".aspx", ".jsp", ".docm", ".xlsm", ".pptm"
    };

    private static readonly Dictionary<string, (string[] MimeTypes, byte[][] Signatures)> AllowedTypes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [".pdf"] = (
                ["application/pdf"],
                [[0x25, 0x50, 0x44, 0x46, 0x2D]]), // %PDF-
            [".png"] = (
                ["image/png"],
                [[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]]),
            [".jpg"] = (
                ["image/jpeg", "image/jpg"],
                [[0xFF, 0xD8, 0xFF]]),
            [".jpeg"] = (
                ["image/jpeg", "image/jpg"],
                [[0xFF, 0xD8, 0xFF]]),
            [".docx"] = (
                ["application/vnd.openxmlformats-officedocument.wordprocessingml.document", "application/zip"],
                [[0x50, 0x4B, 0x03, 0x04]]), // ZIP header
            [".pptx"] = (
                ["application/vnd.openxmlformats-officedocument.presentationml.presentation", "application/zip"],
                [[0x50, 0x4B, 0x03, 0x04]])
        };

    public static string SanitizeFileName(string originalFileName)
    {
        var baseName = Path.GetFileName(originalFileName ?? string.Empty).Trim();
        var cleaned = new StringBuilder(baseName.Length);
        foreach (var ch in baseName)
        {
            if (char.IsLetterOrDigit(ch) || ch is '.' or '-' or '_' or ' ')
            {
                cleaned.Append(ch);
            }
            else
            {
                cleaned.Append('_');
            }
        }

        var result = cleaned.ToString().Trim();
        if (result.Length > 180)
        {
            var ext = Path.GetExtension(result);
            result = result[..Math.Max(1, 180 - ext.Length)] + ext;
        }

        return string.IsNullOrWhiteSpace(result) ? "document" : result;
    }

    public static (string NormalizedExtension, string SafeFileName) Validate(
        string originalFileName,
        string declaredContentType,
        long sizeBytes,
        long maxFileSizeBytes,
        ReadOnlySpan<byte> headerBytes)
    {
        if (sizeBytes <= 0)
        {
            throw new ValidationFailedException(new Dictionary<string, string[]>
            {
                ["file"] = ["Uploaded file cannot be empty."]
            });
        }

        if (sizeBytes > maxFileSizeBytes)
        {
            throw new ValidationFailedException(new Dictionary<string, string[]>
            {
                ["file"] = [$"File exceeds the maximum allowed size of {maxFileSizeBytes / (1024 * 1024)} MB."]
            });
        }

        var safeName = SanitizeFileName(originalFileName);
        var ext = Path.GetExtension(safeName).ToLowerInvariant();

        if (BlockedExtensions.Contains(ext) || !AllowedTypes.TryGetValue(ext, out var spec))
        {
            throw new ValidationFailedException(new Dictionary<string, string[]>
            {
                ["file"] = [$"File type '{ext}' is not allowed. Permitted types: .pdf, .docx, .pptx, .png, .jpg, .jpeg."]
            });
        }

        var mime = (declaredContentType ?? string.Empty).Split(';')[0].Trim();
        if (!spec.MimeTypes.Contains(mime, StringComparer.OrdinalIgnoreCase))
        {
            throw new ValidationFailedException(new Dictionary<string, string[]>
            {
                ["file"] = [$"Declared MIME type '{mime}' does not match extension '{ext}'."]
            });
        }

        var signatureMatched = false;
        foreach (var signature in spec.Signatures)
        {
            if (headerBytes.Length >= signature.Length && headerBytes[..signature.Length].SequenceEqual(signature))
            {
                signatureMatched = true;
                break;
            }
        }

        if (!signatureMatched)
        {
            throw new ValidationFailedException(new Dictionary<string, string[]>
            {
                ["file"] = ["File content signature (magic bytes) does not match the declared file type."]
            });
        }

        return (ext, safeName);
    }

    public static string ComputeSha256Hex(byte[] bytes) =>
        Convert.ToHexStringLower(SHA256.HashData(bytes));
}

/// <summary>
/// Neutralizes spreadsheet formula injection characters in CSV exports (SRS v1.1 FR-RPT-02, §10.3).
/// </summary>
public static class CsvFormulaSanitizer
{
    public static string EscapeCell(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var sanitized = value;
        if (sanitized[0] is '=' or '+' or '-' or '@' or '\t' or '\r')
        {
            sanitized = "'" + sanitized;
        }

        if (sanitized.Contains('"') || sanitized.Contains(',') || sanitized.Contains('\n') || sanitized.Contains('\r'))
        {
            sanitized = "\"" + sanitized.Replace("\"", "\"\"") + "\"";
        }

        return sanitized;
    }

    public static string BuildCsv(IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<string?>> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(',', headers.Select(EscapeCell)));
        foreach (var row in rows)
        {
            sb.AppendLine(string.Join(',', row.Select(EscapeCell)));
        }

        return sb.ToString();
    }
}
