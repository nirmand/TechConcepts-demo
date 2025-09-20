using ProductCatalog.Domain.Entities;
using SharedKernel.Application;

namespace ProductCatalog.Domain.Services;

/// <summary>
/// Domain service for complex business operations that involve multiple aggregates or complex business rules
/// </summary>
public interface IProductCatalogDomainService
{
    /// <summary>
    /// Checks if a product category can be safely deleted based on complex business rules
    /// This involves checking for existing products and potentially other business constraints
    /// </summary>
    Task<Result<bool>> CanDeleteProductCategoryAsync(int categoryId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Transfers a product to a different category with comprehensive business rule validation
    /// This is a complex operation involving multiple aggregates and business rules
    /// </summary>
    Task<Result<Product>> TransferProductToCategoryAsync(int productId, int newCategoryId, CancellationToken cancellationToken = default);
}