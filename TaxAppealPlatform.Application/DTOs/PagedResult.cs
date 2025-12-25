namespace TaxAppealPlatform.Application.DTOs;

/// <summary>
/// Generic paged result wrapper for paginated queries.
/// Provides metadata about pagination (total count, page number, page size).
/// This is a common pattern for handling large datasets efficiently.
/// </summary>
public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}

