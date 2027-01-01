namespace FypManagement.Application.Common;

/// <summary>
/// Standardized single-item API response envelope (SRS v1.1 §8.3).
/// </summary>
public sealed record ApiResponse<T>(T Data, string TraceId);

/// <summary>
/// Standardized paginated collection response envelope (SRS v1.1 §8.3).
/// </summary>
public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    string TraceId)
{
    public static PagedResponse<T> Create(
        IReadOnlyList<T> items,
        int page,
        int pageSize,
        int totalCount,
        string traceId)
    {
        var normalizedPageSize = Math.Clamp(pageSize, 1, PaginationQuery.MaxPageSize);
        var normalizedPage = Math.Max(page, 1);
        var totalPages = totalCount <= 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)normalizedPageSize);

        return new PagedResponse<T>(
            items,
            normalizedPage,
            normalizedPageSize,
            Math.Max(totalCount, 0),
            totalPages,
            traceId);
    }
}

/// <summary>
/// Collection pagination parameters enforcing SRS v1.1 §8.1 bounds.
/// </summary>
public sealed record PaginationQuery(
    int Page = PaginationQuery.DefaultPage,
    int PageSize = PaginationQuery.DefaultPageSize,
    string? SortBy = null,
    string SortDirection = PaginationQuery.DefaultSortDirection)
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
    public const string DefaultSortDirection = "asc";

    public PaginationQuery Normalize()
    {
        var normalizedPage = Page < 1 ? DefaultPage : Page;
        var normalizedPageSize = PageSize < 1
            ? DefaultPageSize
            : Math.Min(PageSize, MaxPageSize);
        var normalizedDirection = string.Equals(SortDirection, "desc", StringComparison.OrdinalIgnoreCase)
            ? "desc"
            : "asc";

        return new PaginationQuery(normalizedPage, normalizedPageSize, SortBy?.Trim(), normalizedDirection);
    }
}
