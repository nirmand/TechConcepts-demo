using Microsoft.EntityFrameworkCore;
using SharedKernel.Application;
using SharedKernel.Domain;
using SharedKernel.Infrastructure.Logging;
using ProductCatalog.Infrastructure.Data;

namespace ProductCatalog.Infrastructure.Repositories;

/// <summary>
/// Base repository implementation for Content bounded context
/// </summary>
/// <typeparam name="T">Entity type</typeparam>
public abstract class BaseRepository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly ContentDbContext Context;
    protected readonly DbSet<T> DbSet;
    protected readonly ILoggingService _logger;

    protected BaseRepository(ContentDbContext context, ILoggingService logger)
    {
        Context = context;
        DbSet = context.Set<T>();
        _logger = logger;
    }

    public virtual async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching {EntityType} with ID: {Id}", typeof(T).Name, id);
            var entity = await DbSet.FindAsync(new object[] { id }, cancellationToken);
            
            if (entity == null)
                _logger.LogWarning("{EntityType} with ID {Id} not found", typeof(T).Name, id);
            else
                _logger.LogDebug("Successfully retrieved {EntityType} with ID: {Id}", typeof(T).Name, id);
                
            return entity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching {EntityType} with ID: {Id}", typeof(T).Name, id);
            throw;
        }
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching all {EntityType} entities", typeof(T).Name);
            var entities = await DbSet.ToListAsync(cancellationToken);
            _logger.LogDebug("Successfully retrieved {Count} {EntityType} entities", entities.Count, typeof(T).Name);
            return entities;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching all {EntityType} entities", typeof(T).Name);
            throw;
        }
    }

    public virtual async Task<PagedResult<T>> GetPagedAsync(PaginationRequest pagination, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching paged {EntityType} entities - Page: {Page}, PageSize: {PageSize}", 
                typeof(T).Name, pagination.Page, pagination.PageSize);

            var totalCount = await DbSet.CountAsync(cancellationToken);
            
            if (totalCount == 0)
            {
                _logger.LogDebug("No {EntityType} entities found", typeof(T).Name);
                return PagedResult<T>.Empty(pagination);
            }

            var entities = await DbSet
                .Skip(pagination.Skip)
                .Take(pagination.Take)
                .ToListAsync(cancellationToken);

            _logger.LogDebug("Successfully retrieved {Count} of {TotalCount} {EntityType} entities for page {Page}", 
                entities.Count, totalCount, typeof(T).Name, pagination.Page);

            return PagedResult<T>.Create(entities, totalCount, pagination);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching paged {EntityType} entities", typeof(T).Name);
            throw;
        }
    }

    public virtual async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Adding new {EntityType} entity", typeof(T).Name);
            var entry = await DbSet.AddAsync(entity, cancellationToken);
            _logger.LogDebug("Successfully added {EntityType} entity to context", typeof(T).Name);
            return entry.Entity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding {EntityType} entity", typeof(T).Name);
            throw;
        }
    }

    public virtual async Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Updating {EntityType} entity with ID: {Id}", typeof(T).Name, entity.Id);
            DbSet.Update(entity);
            _logger.LogDebug("Successfully updated {EntityType} entity with ID: {Id}", typeof(T).Name, entity.Id);
            return await Task.FromResult(entity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating {EntityType} entity with ID: {Id}", typeof(T).Name, entity.Id);
            throw;
        }
    }

    public virtual async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Deleting {EntityType} entity with ID: {Id}", typeof(T).Name, id);
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity != null)
            {
                DbSet.Remove(entity);
                _logger.LogDebug("Successfully marked {EntityType} entity with ID: {Id} for deletion", typeof(T).Name, id);
            }
            else
            {
                _logger.LogWarning("Attempted to delete non-existent {EntityType} entity with ID: {Id}", typeof(T).Name, id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting {EntityType} entity with ID: {Id}", typeof(T).Name, id);
            throw;
        }
    }

    public virtual async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Checking existence of {EntityType} entity with ID: {Id}", typeof(T).Name, id);
            var exists = await DbSet.AnyAsync(e => e.Id == id, cancellationToken);
            _logger.LogDebug("{EntityType} entity with ID {Id} exists: {Exists}", typeof(T).Name, id, exists);
            return exists;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking existence of {EntityType} entity with ID: {Id}", typeof(T).Name, id);
            throw;
        }
    }
}
