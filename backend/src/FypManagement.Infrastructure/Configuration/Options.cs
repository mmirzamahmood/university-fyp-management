using System.ComponentModel.DataAnnotations;

namespace FypManagement.Infrastructure.Configuration;

public sealed class FileStorageOptions
{
    public const string SectionName = "FileStorage";

    [Required]
    public string Provider { get; set; } = "Local";

    [Required]
    public string LocalRootPath { get; set; } = "./private-uploads";

    [Range(1, 104_857_600)]
    public long MaxFileSizeBytes { get; set; } = 10_485_760;
}

public sealed class EmailOptions
{
    public const string SectionName = "Email";

    [Required]
    public string Provider { get; set; } = "ConsoleLog";
}

public sealed class CorsOptions
{
    public const string SectionName = "Cors";

    /// <summary>
    /// Comma-separated allowed origin URLs (matches Cors__AllowedOrigins in .env.example).
    /// </summary>
    public string AllowedOrigins { get; set; } = string.Empty;

    public string[] GetAllowedOriginList()
    {
        if (string.IsNullOrWhiteSpace(AllowedOrigins))
        {
            return [];
        }

        return AllowedOrigins
            .Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(origin => Uri.TryCreate(origin, UriKind.Absolute, out _))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}
