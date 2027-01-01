using FypManagement.Application.Common;
using FypManagement.Domain.Entities;
using FypManagement.Domain.Enums;
using FypManagement.Infrastructure.Configuration;
using FypManagement.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FypManagement.Infrastructure.Services;

public sealed class AuditWriter(
    ApplicationDbContext db,
    ICurrentUser currentUser,
    ISystemClock clock) : IAuditWriter
{
    public void Add(
        string action,
        string entityType,
        string entityId,
        AuditOutcome outcome,
        string safeChangeSummary,
        Guid? actorUserId = null)
    {
        var sanitizedSummary = safeChangeSummary.Length > 980
            ? safeChangeSummary[..980]
            : safeChangeSummary;

        db.AuditLogs.Add(new AuditLog
        {
            ActorUserId = actorUserId ?? currentUser.UserId,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Outcome = outcome,
            CorrelationId = string.IsNullOrWhiteSpace(currentUser.CorrelationId) ? Guid.NewGuid().ToString("N") : currentUser.CorrelationId,
            SafeChangeSummary = sanitizedSummary,
            OccurredAtUtc = clock.UtcNow
        });
    }
}

public sealed class LocalPrivateFileStorage : IFileStorageService
{
    private readonly string _rootPath;

    public LocalPrivateFileStorage(IOptions<FileStorageOptions> options)
    {
        _rootPath = Path.GetFullPath(options.Value.LocalRootPath);
        Directory.CreateDirectory(_rootPath);
    }

    public async Task<StoredFileResult> SaveAsync(
        Stream content,
        string extension,
        CancellationToken cancellationToken = default)
    {
        var storageKey = $"{Guid.CreateVersion7():N}{extension}";
        var fullPath = ResolveSafePath(storageKey);

        await using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);
        var bytes = buffer.ToArray();

        await File.WriteAllBytesAsync(fullPath, bytes, cancellationToken);
        var sha = FileSignatureValidator.ComputeSha256Hex(bytes);

        return new StoredFileResult(storageKey, bytes.LongLength, sha);
    }

    public Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolveSafePath(storageKey);
        if (!File.Exists(fullPath))
        {
            return Task.FromResult<Stream?>(null);
        }

        Stream stream = File.OpenRead(fullPath);
        return Task.FromResult<Stream?>(stream);
    }

    public Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolveSafePath(storageKey);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    private string ResolveSafePath(string storageKey)
    {
        var fileNameOnly = Path.GetFileName(storageKey);
        var combined = Path.GetFullPath(Path.Combine(_rootPath, fileNameOnly));
        if (!combined.StartsWith(_rootPath, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Invalid storage key path.");
        }

        return combined;
    }
}

public sealed class ConsoleLogNotificationSender(ILogger<ConsoleLogNotificationSender> logger) : INotificationSender
{
    public Task SendAsync(
        string recipientEmail,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Email adapter (dev/no-op): To={Recipient} Subject={Subject} Length={Length}", recipientEmail, subject, body.Length);
        return Task.CompletedTask;
    }
}
