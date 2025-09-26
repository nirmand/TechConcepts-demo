namespace SharedKernel.Configuration;

/// <summary>
/// Pagination configuration settings for the application
/// These values can be overridden via appsettings.json or environment variables
/// </summary>
public static class PaginationSettings
{
    /// <summary>
    /// Default page size when none is specified
    /// </summary>
    public const int DefaultPageSize = 10;
    
    /// <summary>
    /// Maximum allowed page size to prevent performance issues
    /// </summary>
    public const int MaxPageSize = 100;
    
    /// <summary>
    /// Minimum allowed page size
    /// </summary>
    public const int MinPageSize = 1;
    
    /// <summary>
    /// Validates and returns a safe page size within acceptable bounds
    /// </summary>
    /// <param name="requestedPageSize">The requested page size</param>
    /// <returns>A validated page size within acceptable bounds</returns>
    public static int GetValidatedPageSize(int? requestedPageSize)
    {
        if (!requestedPageSize.HasValue)
            return DefaultPageSize;
            
        return Math.Max(MinPageSize, Math.Min(requestedPageSize.Value, MaxPageSize));
    }
}