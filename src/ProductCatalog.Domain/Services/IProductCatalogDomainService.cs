using ProductCatalog.Domain.Entities;
using SharedKernel.Application;

namespace ProductCatalog.Domain.Services;

/// <summary>
/// Domain service for complex business operations that involve multiple aggregates
/// </summary>
public interface IProductCatalogDomainService
{
    /// <summary>
    /// Checks if a product category can be safely deleted
    /// </summary>
    Task<Result<bool>> CanDeleteProductCategoryAsync(int categoryId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Transfers a product to a different category with business rule validation
    /// </summary>
    Task<Result<Product>> TransferProductToCategoryAsync(int productId, int newCategoryId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates if a product category name is unique across the catalog
    /// </summary>
    Task<Result<bool>> IsProductCategoryNameUniqueAsync(string categoryName, int? excludeCategoryId = null, CancellationToken cancellationToken = default);
}