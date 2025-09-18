using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Repositories;
using ProductCatalog.Domain.Services;
using SharedKernel.Application;

namespace ProductCatalog.Infrastructure.Services;

/// <summary>
/// Implementation of domain service for product catalog business operations
/// </summary>
public class ProductCatalogDomainService : IProductCatalogDomainService
{
    private readonly IProductCategoryRepository _categoryRepository;
    private readonly IProductRepository _productRepository;

    public ProductCatalogDomainService(
        IProductCategoryRepository categoryRepository,
        IProductRepository productRepository)
    {
        _categoryRepository = categoryRepository;
        _productRepository = productRepository;
    }

    public async Task<Result<bool>> CanDeleteProductCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        try
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId, cancellationToken);
            if (category == null)
            {
                return Result<bool>.Failure("Product category not found");
            }

            var productsInCategory = await _productRepository.GetByProductCategoryIdAsync(categoryId, cancellationToken);
            if (productsInCategory.Any())
            {
                return Result<bool>.Failure("Cannot delete category that contains products");
            }

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Error checking if category can be deleted: {ex.Message}");
        }
    }

    public async Task<Result<Product>> TransferProductToCategoryAsync(int productId, int newCategoryId, CancellationToken cancellationToken = default)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
            if (product == null)
            {
                return Result<Product>.Failure("Product not found");
            }

            var newCategory = await _categoryRepository.GetByIdAsync(newCategoryId, cancellationToken);
            if (newCategory == null)
            {
                return Result<Product>.Failure("Target category not found");
            }

            // Business rule: Check if the product already exists in the target category
            var existingProductInCategory = await _productRepository.GetByNameAndProductCategoryAsync(
                product.ProductName.Value, newCategoryId, cancellationToken);
            
            if (existingProductInCategory != null)
            {
                return Result<Product>.Failure("A product with the same name already exists in the target category");
            }

            product.UpdateProductCategory(newCategoryId);
            return Result<Product>.Success(product);
        }
        catch (Exception ex)
        {
            return Result<Product>.Failure($"Error transferring product: {ex.Message}");
        }
    }

    public async Task<Result<bool>> IsProductCategoryNameUniqueAsync(string categoryName, int? excludeCategoryId = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var existingCategory = await _categoryRepository.GetByNameAsync(categoryName, cancellationToken);
            
            if (existingCategory == null)
            {
                return Result<bool>.Success(true);
            }

            if (excludeCategoryId.HasValue && existingCategory.Id == excludeCategoryId.Value)
            {
                return Result<bool>.Success(true);
            }

            return Result<bool>.Success(false);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Error checking category name uniqueness: {ex.Message}");
        }
    }
}