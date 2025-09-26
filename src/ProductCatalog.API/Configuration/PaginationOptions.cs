using SharedKernel.Configuration;

namespace ProductCatalog.API.Configuration;

/// <summary>
/// Configuration options for pagination behavior
/// </summary>
public class PaginationOptions
{
    /// <summary>
    /// Configuration section name in appsettings.json
    /// </summary>
    public const string SectionName = "Pagination";
    
    /// <summary>
    /// Default page size when none is specified
    /// </summary>
    public int DefaultPageSize { get; set; } = PaginationSettings.DefaultPageSize;
    
    /// <summary>
    /// Maximum allowed page size to prevent performance issues
    /// </summary>
    public int MaxPageSize { get; set; } = PaginationSettings.MaxPageSize;
    
    /// <summary>
    /// Minimum allowed page size
    /// </summary>
    public int MinPageSize { get; set; } = PaginationSettings.MinPageSize;
    
    /// <summary>
    /// Validates and returns a safe page size within configured bounds
    /// </summary>
    /// <param name="requestedPageSize">The requested page size</param>
    /// <returns>A validated page size within configured bounds</returns>
    public int GetValidatedPageSize(int? requestedPageSize)
    {
        if (!requestedPageSize.HasValue)
            return DefaultPageSize;
            
        return Math.Max(MinPageSize, Math.Min(requestedPageSize.Value, MaxPageSize));
    }
}