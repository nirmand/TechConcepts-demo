using AutoMapper;
using SharedKernel.Application;
using SharedKernel.Infrastructure.Logging;
using SharedKernel.Exceptions;
using ProductCatalog.Application.DTOs;
using ProductCatalog.Application.Queries;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Handlers;

/// <summary>
/// Handler for GetAllProductCategoriesQuery
/// </summary>
public class GetAllProductCategoriesQueryHandler : IQueryHandler<GetAllProductCategoriesQuery, GetProductCategoriesResponse>
{
    private readonly IProductCategoryRepository _productCategoryRepository;
    private readonly IMapper _mapper;
    private readonly ILoggingService _logger;

    public GetAllProductCategoriesQueryHandler(
        IProductCategoryRepository productCategoryRepository,
        IMapper mapper,
        ILoggingService logger)
    {
        _productCategoryRepository = productCategoryRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<GetProductCategoriesResponse> Handle(GetAllProductCategoriesQuery request, CancellationToken cancellationToken)
    {
        var logContext = LogContext.Create("GetAllProductCategories");
        
        try
        {
            _logger.LogOperationStart<ProductCategory>(logContext, "Retrieving product categories with IncludeProducts: {IncludeProducts}, Pagination: {UsePagination}", 
                request.IncludeProducts, request.Pagination != null);

            if (request.Pagination != null)
            {
                // Use pagination
                if (request.IncludeProducts)
                {
                    var pagedResult = await _productCategoryRepository.GetPagedProductCategoriesWithProductsAsync(request.Pagination, cancellationToken);
                    var productCategoryDtos = _mapper.Map<IEnumerable<GetProductCategoryResponse>>(pagedResult.Items);

                    _logger.LogOperationSuccess<ProductCategory>(logContext, "Successfully retrieved {Count} of {TotalCount} product categories with products for page {Page}", 
                        pagedResult.Count, pagedResult.TotalCount, pagedResult.Page);

                    return new GetProductCategoriesResponse
                    {
                        ProductCategories = productCategoryDtos,
                        TotalCount = pagedResult.TotalCount,
                        Page = pagedResult.Page,
                        PageSize = pagedResult.PageSize,
                        HasNextPage = pagedResult.HasNextPage,
                        HasPreviousPage = pagedResult.HasPreviousPage
                    };
                }
                else
                {
                    var pagedResult = await _productCategoryRepository.GetPagedAsync(request.Pagination, cancellationToken);
                    var productCategoryDtos = _mapper.Map<IEnumerable<GetProductCategoryResponse>>(pagedResult.Items);

                    _logger.LogOperationSuccess<ProductCategory>(logContext, "Successfully retrieved {Count} of {TotalCount} product categories for page {Page}", 
                        pagedResult.Count, pagedResult.TotalCount, pagedResult.Page);

                    return new GetProductCategoriesResponse
                    {
                        ProductCategories = productCategoryDtos,
                        TotalCount = pagedResult.TotalCount,
                        Page = pagedResult.Page,
                        PageSize = pagedResult.PageSize,
                        HasNextPage = pagedResult.HasNextPage,
                        HasPreviousPage = pagedResult.HasPreviousPage
                    };
                }
            }
            else
            {
                // Get all categories (backward compatibility)
                var productCategories = request.IncludeProducts
                    ? await _productCategoryRepository.GetProductCategoriesWithProductsAsync(cancellationToken)
                    : await _productCategoryRepository.GetAllAsync(cancellationToken);

                var productCategoryDtos = _mapper.Map<IEnumerable<GetProductCategoryResponse>>(productCategories);

                _logger.LogOperationSuccess<ProductCategory>(logContext, "Successfully retrieved {Count} product categories", productCategories.Count());

                return new GetProductCategoriesResponse
                {
                    ProductCategories = productCategoryDtos,
                    TotalCount = productCategories.Count()
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogOperationError<ProductCategory>(logContext, ex, "Error retrieving product categories");
            throw;
        }
    }
}

/// <summary>
/// Handler for GetProductCategoryByIdQuery
/// </summary>
public class GetProductCategoryByIdQueryHandler : IQueryHandler<GetProductCategoryByIdQuery, GetProductCategoryResponse>
{
    private readonly IProductCategoryRepository _productCategoryRepository;
    private readonly IMapper _mapper;
    private readonly ILoggingService _logger;

    public GetProductCategoryByIdQueryHandler(
        IProductCategoryRepository productCategoryRepository,
        IMapper mapper,
        ILoggingService logger)
    {
        _productCategoryRepository = productCategoryRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<GetProductCategoryResponse> Handle(GetProductCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var logContext = LogContext.Create("GetProductCategoryById");
        
        try
        {
            _logger.LogOperationStart<ProductCategory>(logContext, "Retrieving product category with ID: {ProductCategoryId}", request.Id);

            var productCategory = await _productCategoryRepository.GetByIdAsync(request.Id, cancellationToken);

            if (productCategory == null)
            {
                _logger.LogOperationWarning<ProductCategory>(logContext, "Product category with ID {ProductCategoryId} not found", request.Id);
                throw new EntityNotFoundException(nameof(ProductCategory), request.Id);
            }

            _logger.LogOperationSuccess<ProductCategory>(logContext, "Successfully retrieved product category with ID: {ProductCategoryId}", request.Id);

            return _mapper.Map<GetProductCategoryResponse>(productCategory);
        }
        catch (Exception ex)
        {
            _logger.LogOperationError<ProductCategory>(logContext, ex, "Error retrieving product category with ID: {ProductCategoryId}", request.Id);
            throw;
        }
    }
}