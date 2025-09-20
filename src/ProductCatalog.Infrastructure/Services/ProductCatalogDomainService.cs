using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Repositories;
using ProductCatalog.Domain.Services;
using SharedKernel.Application;
using SharedKernel.Infrastructure.Logging;

namespace ProductCatalog.Infrastructure.Services;

/// <summary>
/// Implementation of domain service for product catalog business operations
/// </summary>
public class ProductCatalogDomainService : IProductCatalogDomainService
{
    private readonly IProductCategoryRepository _categoryRepository;
    private readonly IProductRepository _productRepository;
    private readonly ILoggingService _logger;

    public ProductCatalogDomainService(
        IProductCategoryRepository categoryRepository,
        IProductRepository productRepository,
        ILoggingService logger)
    {
        _categoryRepository = categoryRepository;
        _productRepository = productRepository;
        _logger = logger;
    }

    public async Task<Result<bool>> CanDeleteProductCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Checking if ProductCategory {CategoryId} can be deleted", categoryId);
            
            var category = await _categoryRepository.GetByIdAsync(categoryId, cancellationToken);
            if (category == null)
            {
                _logger.LogWarning("ProductCategory {CategoryId} not found for deletion check", categoryId);
                return Result<bool>.Failure("Product category not found");
            }

            var productsInCategory = await _productRepository.GetByProductCategoryIdAsync(categoryId, cancellationToken);
            if (productsInCategory.Any())
            {
                _logger.LogWarning("ProductCategory {CategoryId} cannot be deleted - contains {ProductCount} products", 
                    categoryId, productsInCategory.Count());
                return Result<bool>.Failure("Cannot delete category that contains products");
            }

            _logger.LogInformation("ProductCategory {CategoryId} can be safely deleted", categoryId);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if ProductCategory {CategoryId} can be deleted", categoryId);
            return Result<bool>.Failure($"Error checking if category can be deleted: {ex.Message}");
        }
    }

    public async Task<Result<Product>> TransferProductToCategoryAsync(int productId, int newCategoryId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Transferring Product {ProductId} to ProductCategory {NewCategoryId}", productId, newCategoryId);
            
            var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
            if (product == null)
            {
                _logger.LogWarning("Product {ProductId} not found for transfer", productId);
                return Result<Product>.Failure("Product not found");
            }

            var newCategory = await _categoryRepository.GetByIdAsync(newCategoryId, cancellationToken);
            if (newCategory == null)
            {
                _logger.LogWarning("Target ProductCategory {NewCategoryId} not found for Product {ProductId} transfer", newCategoryId, productId);
                return Result<Product>.Failure("Target category not found");
            }

            // Business rule: Check if the product already exists in the target category
            var existingProductInCategory = await _productRepository.GetByNameAndProductCategoryAsync(
                product.ProductName.Value, newCategoryId, cancellationToken);
            
            if (existingProductInCategory != null)
            {
                _logger.LogWarning("Product transfer failed - Product with name '{ProductName}' already exists in target ProductCategory {NewCategoryId}", 
                    product.ProductName.Value, newCategoryId);
                return Result<Product>.Failure("A product with the same name already exists in the target category");
            }

            var oldCategoryId = product.ProductCategoryId;
            product.UpdateProductCategory(newCategoryId);
            
            _logger.LogInformation("Product {ProductId} successfully transferred from ProductCategory {OldCategoryId} to ProductCategory {NewCategoryId}", 
                productId, oldCategoryId, newCategoryId);
            return Result<Product>.Success(product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error transferring Product {ProductId} to ProductCategory {NewCategoryId}", productId, newCategoryId);
            return Result<Product>.Failure($"Error transferring product: {ex.Message}");
        }
    }

    public async Task<Result<bool>> IsProductCategoryNameUniqueAsync(string categoryName, int? excludeCategoryId = null, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Checking uniqueness of ProductCategory name '{CategoryName}', excluding ID: {ExcludeCategoryId}", 
                categoryName, excludeCategoryId?.ToString() ?? "none");
            
            var existingCategory = await _categoryRepository.GetByNameAsync(categoryName, cancellationToken);
            
            if (existingCategory == null)
            {
                _logger.LogDebug("ProductCategory name '{CategoryName}' is unique", categoryName);
                return Result<bool>.Success(true);
            }

            if (excludeCategoryId.HasValue && existingCategory.Id == excludeCategoryId.Value)
            {
                _logger.LogDebug("ProductCategory name '{CategoryName}' is unique (excluding current category {ExcludeCategoryId})", 
                    categoryName, excludeCategoryId.Value);
                return Result<bool>.Success(true);
            }

            _logger.LogWarning("ProductCategory name '{CategoryName}' is not unique - found existing category with ID {ExistingCategoryId}", 
                categoryName, existingCategory.Id);
            return Result<bool>.Success(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking uniqueness of ProductCategory name '{CategoryName}'", categoryName);
            return Result<bool>.Failure($"Error checking category name uniqueness: {ex.Message}");
        }
    }
}