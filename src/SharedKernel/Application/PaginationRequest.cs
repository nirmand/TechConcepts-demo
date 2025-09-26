namespace SharedKernel.Application;

/// <summary>
/// Represents pagination parameters for queries
/// </summary>
public class PaginationRequest
{
    private int _page = 1;
    private int _pageSize = 20;

    /// <summary>
    /// Page number (1-based)
    /// </summary>
    public int Page 
    { 
        get => _page; 
        set => _page = value < 1 ? 1 : value; 
    }

    /// <summary>
    /// Number of items per page (max 100)
    /// </summary>
    public int PageSize 
    { 
        get => _pageSize; 
        set => _pageSize = value switch
        {
            < 1 => 20,
            > 100 => 100,
            _ => value
        };
    }

    /// <summary>
    /// Number of items to skip
    /// </summary>
    public int Skip => (Page - 1) * PageSize;

    /// <summary>
    /// Number of items to take
    /// </summary>
    public int Take => PageSize;

    /// <summary>
    /// Create pagination request with default values (page 1, size 20)
    /// </summary>
    public PaginationRequest() { }

    /// <summary>
    /// Create pagination request with specified values
    /// </summary>
    /// <param name="page">Page number (1-based)</param>
    /// <param name="pageSize">Number of items per page</param>
    public PaginationRequest(int page, int pageSize)
    {
        Page = page;
        PageSize = pageSize;
    }
}