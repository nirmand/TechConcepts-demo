using Microsoft.EntityFrameworkCore;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Repositories;
using ProductCatalog.Infrastructure.Data;
using SharedKernel.Application;
using SharedKernel.Infrastructure.Logging;

namespace ProductCatalog.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Product entity
/// </summary>
public class ProductRepository : BaseRepository<Product>, IProductRepository
{
    public ProductRepository(ContentDbContext context, ILoggingService logger) : base(context, logger)
    {
    }

    public async Task<IEnumerable<Product>> GetByProductCategoryIdAsync(int productCategoryId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching Products by ProductCategory ID: {ProductCategoryId}", productCategoryId);
            var result = await DbSet
                .Where(t => t.ProductCategoryId == productCategoryId)
                .ToListAsync(cancellationToken);
            _logger.LogDebug("Successfully retrieved {Count} Products for ProductCategory ID: {ProductCategoryId}", result.Count, productCategoryId);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching Products by ProductCategory ID: {ProductCategoryId}", productCategoryId);
            throw;
        }
    }

    public async Task<PagedResult<Product>> GetPagedByProductCategoryIdAsync(int productCategoryId, PaginationRequest pagination, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching paged Products by ProductCategory ID: {ProductCategoryId} - Page: {Page}, PageSize: {PageSize}", 
                productCategoryId, pagination.Page, pagination.PageSize);

            var query = DbSet.Where(t => t.ProductCategoryId == productCategoryId);
            var totalCount = await query.CountAsync(cancellationToken);
            
            if (totalCount == 0)
            {
                _logger.LogDebug("No Products found for ProductCategory ID: {ProductCategoryId}", productCategoryId);
                return PagedResult<Product>.Empty(pagination);
            }

            var products = await query
                .Skip(pagination.Skip)
                .Take(pagination.Take)
                .ToListAsync(cancellationToken);

            _logger.LogDebug("Successfully retrieved {Count} of {TotalCount} Products for ProductCategory ID: {ProductCategoryId}, page {Page}", 
                products.Count, totalCount, productCategoryId, pagination.Page);

            return PagedResult<Product>.Create(products, totalCount, pagination);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching paged Products by ProductCategory ID: {ProductCategoryId}", productCategoryId);
            throw;
        }
    }

    public async Task<Product?> GetByNameAndProductCategoryAsync(string productName, int productCategoryId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching Product by name: {ProductName} and ProductCategory ID: {ProductCategoryId}", productName, productCategoryId);
            var result = await DbSet
                .FirstOrDefaultAsync(t => t.ProductName == productName && t.ProductCategoryId == productCategoryId, cancellationToken);
            
            if (result == null)
                _logger.LogDebug("Product with name '{ProductName}' in ProductCategory {ProductCategoryId} not found", productName, productCategoryId);
            else
                _logger.LogDebug("Found Product with name '{ProductName}' in ProductCategory {ProductCategoryId}, ID: {Id}", productName, productCategoryId, result.Id);
                
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching Product by name: {ProductName} and ProductCategory ID: {ProductCategoryId}", productName, productCategoryId);
            throw;
        }
    }

    
    public async Task<bool> ExistsByNameAndProductCategoryAsync(string productName, int productCategoryId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Checking if Product exists by name: {ProductName} and ProductCategory ID: {ProductCategoryId}", productName, productCategoryId);
            var exists = await DbSet
                .AnyAsync(t => t.ProductName == productName && t.ProductCategoryId == productCategoryId, cancellationToken);
            _logger.LogDebug("Product with name '{ProductName}' in ProductCategory {ProductCategoryId} exists: {Exists}", productName, productCategoryId, exists);
            return exists;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking Product existence by name: {ProductName} and ProductCategory ID: {ProductCategoryId}", productName, productCategoryId);
            throw;
        }
    }

    public async Task<bool> ExistsByNameAndProductCategoryAsync(string productName, int productCategoryId, int excludeId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Checking if Product exists by name: {ProductName} and ProductCategory ID: {ProductCategoryId}, excluding ID: {ExcludeId}", productName, productCategoryId, excludeId);
            var exists = await DbSet
                .AnyAsync(t => t.ProductName == productName && t.ProductCategoryId == productCategoryId && t.Id != excludeId, cancellationToken);
            _logger.LogDebug("Product with name '{ProductName}' in ProductCategory {ProductCategoryId} (excluding ID {ExcludeId}) exists: {Exists}", productName, productCategoryId, excludeId, exists);
            return exists;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking Product existence by name: {ProductName} and ProductCategory ID: {ProductCategoryId}, excluding ID: {ExcludeId}", productName, productCategoryId, excludeId);
            throw;
        }
    }

    public override async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching Product with ProductCategory by ID: {Id}", id);
            var result = await DbSet
                .Include(t => t.ProductCategory)
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
            
            if (result == null)
                _logger.LogDebug("Product with ID {Id} not found", id);
            else
                _logger.LogDebug("Successfully retrieved Product with ID: {Id}, ProductCategory: {ProductCategoryName}", id, result.ProductCategory?.ProductCategoryName ?? "N/A");
                
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching Product with ProductCategory by ID: {Id}", id);
            throw;
        }
    }

    public override async Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching all Products with ProductCategories");
            var result = await DbSet
                .Include(t => t.ProductCategory)
                .ToListAsync(cancellationToken);
            _logger.LogDebug("Successfully retrieved {Count} Products with ProductCategories", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching all Products with ProductCategories");
            throw;
        }
    }
}
