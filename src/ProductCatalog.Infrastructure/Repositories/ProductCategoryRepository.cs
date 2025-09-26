using Microsoft.EntityFrameworkCore;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Repositories;
using ProductCatalog.Infrastructure.Data;
using SharedKernel.Application;
using SharedKernel.Infrastructure.Logging;

namespace ProductCatalog.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for ProductCategory aggregate
/// </summary>
public class ProductCategoryRepository : BaseRepository<ProductCategory>, IProductCategoryRepository
{
    public ProductCategoryRepository(ContentDbContext context, ILoggingService logger) : base(context, logger)
    {
    }

    public async Task<ProductCategory?> GetByNameAsync(string productCategoryName, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching ProductCategory by name: {ProductCategoryName}", productCategoryName);
            var result = await DbSet
                .FirstOrDefaultAsync(s => s.ProductCategoryName == productCategoryName, cancellationToken);
            
            if (result == null)
                _logger.LogDebug("ProductCategory with name '{ProductCategoryName}' not found", productCategoryName);
            else
                _logger.LogDebug("Found ProductCategory with name '{ProductCategoryName}', ID: {Id}", productCategoryName, result.Id);
                
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching ProductCategory by name: {ProductCategoryName}", productCategoryName);
            throw;
        }
    }

    public async Task<IEnumerable<ProductCategory>> GetProductCategoriesWithProductsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching all ProductCategories with Products");
            var result = await DbSet
                .Include(s => s.Products)
                .ToListAsync(cancellationToken);
            _logger.LogDebug("Successfully retrieved {Count} ProductCategories with Products", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching ProductCategories with Products");
            throw;
        }
    }

    public async Task<PagedResult<ProductCategory>> GetPagedProductCategoriesWithProductsAsync(PaginationRequest pagination, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching paged ProductCategories with Products - Page: {Page}, PageSize: {PageSize}", 
                pagination.Page, pagination.PageSize);

            var query = DbSet.Include(s => s.Products);
            var totalCount = await query.CountAsync(cancellationToken);
            
            if (totalCount == 0)
            {
                _logger.LogDebug("No ProductCategories found");
                return PagedResult<ProductCategory>.Empty(pagination);
            }

            var categories = await query
                .Skip(pagination.Skip)
                .Take(pagination.Take)
                .ToListAsync(cancellationToken);

            _logger.LogDebug("Successfully retrieved {Count} of {TotalCount} ProductCategories with Products for page {Page}", 
                categories.Count, totalCount, pagination.Page);

            return PagedResult<ProductCategory>.Create(categories, totalCount, pagination);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching paged ProductCategories with Products");
            throw;
        }
    }

    public async Task<bool> ExistsByNameAsync(string productCategoryName, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Checking if ProductCategory exists by name: {ProductCategoryName}", productCategoryName);
            var exists = await DbSet
                .AnyAsync(s => s.ProductCategoryName == productCategoryName, cancellationToken);
            _logger.LogDebug("ProductCategory with name '{ProductCategoryName}' exists: {Exists}", productCategoryName, exists);
            return exists;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking ProductCategory existence by name: {ProductCategoryName}", productCategoryName);
            throw;
        }
    }

    public async Task<bool> ExistsByNameAsync(string productCategoryName, int excludeId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Checking if ProductCategory exists by name: {ProductCategoryName}, excluding ID: {ExcludeId}", productCategoryName, excludeId);
            var exists = await DbSet
                .AnyAsync(s => s.ProductCategoryName == productCategoryName && s.Id != excludeId, cancellationToken);
            _logger.LogDebug("ProductCategory with name '{ProductCategoryName}' (excluding ID {ExcludeId}) exists: {Exists}", productCategoryName, excludeId, exists);
            return exists;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking ProductCategory existence by name: {ProductCategoryName}, excluding ID: {ExcludeId}", productCategoryName, excludeId);
            throw;
        }
    }

    public override async Task<ProductCategory?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching ProductCategory with Products by ID: {Id}", id);
            var result = await DbSet
                .Include(s => s.Products)
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
            
            if (result == null)
                _logger.LogDebug("ProductCategory with ID {Id} not found", id);
            else
                _logger.LogDebug("Successfully retrieved ProductCategory with ID: {Id}, Products count: {ProductsCount}", id, result.Products?.Count ?? 0);
                
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching ProductCategory with Products by ID: {Id}", id);
            throw;
        }
    }

    public override async Task<IEnumerable<ProductCategory>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching all ProductCategories");
            var result = await DbSet.ToListAsync(cancellationToken);
            _logger.LogDebug("Successfully retrieved {Count} ProductCategories", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching all ProductCategories");
            throw;
        }
    }
}
