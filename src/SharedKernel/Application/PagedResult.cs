namespace SharedKernel.Application;

/// <summary>
/// Represents a paginated result set
/// </summary>
/// <typeparam name="T">Type of items in the result</typeparam>
public class PagedResult<T>
{
    /// <summary>
    /// The items in the current page
    /// </summary>
    public IEnumerable<T> Items { get; init; } = Enumerable.Empty<T>();

    /// <summary>
    /// Current page number (1-based)
    /// </summary>
    public int Page { get; init; }

    /// <summary>
    /// Number of items per page
    /// </summary>
    public int PageSize { get; init; }

    /// <summary>
    /// Total number of items across all pages
    /// </summary>
    public int TotalCount { get; init; }

    /// <summary>
    /// Total number of pages
    /// </summary>
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    /// <summary>
    /// Whether there is a next page
    /// </summary>
    public bool HasNextPage => Page < TotalPages;

    /// <summary>
    /// Whether there is a previous page
    /// </summary>
    public bool HasPreviousPage => Page > 1;

    /// <summary>
    /// Whether this is the first page
    /// </summary>
    public bool IsFirstPage => Page == 1;

    /// <summary>
    /// Whether this is the last page
    /// </summary>
    public bool IsLastPage => Page >= TotalPages;

    /// <summary>
    /// Number of items in the current page
    /// </summary>
    public int Count => Items.Count();

    /// <summary>
    /// Create a paged result
    /// </summary>
    /// <param name="items">Items for the current page</param>
    /// <param name="totalCount">Total number of items</param>
    /// <param name="pagination">Pagination request</param>
    public static PagedResult<T> Create(IEnumerable<T> items, int totalCount, PaginationRequest pagination)
    {
        return new PagedResult<T>
        {
            Items = items,
            TotalCount = totalCount,
            Page = pagination.Page,
            PageSize = pagination.PageSize
        };
    }

    /// <summary>
    /// Create an empty paged result
    /// </summary>
    /// <param name="pagination">Pagination request</param>
    public static PagedResult<T> Empty(PaginationRequest pagination)
    {
        return new PagedResult<T>
        {
            Items = Enumerable.Empty<T>(),
            TotalCount = 0,
            Page = pagination.Page,
            PageSize = pagination.PageSize
        };
    }
}