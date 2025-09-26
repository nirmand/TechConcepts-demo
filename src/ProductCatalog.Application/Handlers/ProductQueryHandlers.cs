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
/// Handler for GetAllProductsQuery
/// </summary>
public class GetAllProductsQueryHandler : IQueryHandler<GetAllProductsQuery, GetProductsResponse>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    private readonly ILoggingService _logger;

    public GetAllProductsQueryHandler(
        IProductRepository productRepository,
        IMapper mapper,
        ILoggingService logger)
    {
        _productRepository = productRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<GetProductsResponse> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var logContext = LogContext.Create("GetAllProducts");
        
        try
        {
            _logger.LogOperationStart<Product>(logContext, "Retrieving products with pagination: {UsePagination}", 
                request.Pagination != null);

            if (request.Pagination != null)
            {
                // Use pagination
                var pagedResult = await _productRepository.GetPagedAsync(request.Pagination, cancellationToken);
                var productDtos = _mapper.Map<IEnumerable<GetProductResponse>>(pagedResult.Items);

                _logger.LogOperationSuccess<Product>(logContext, "Successfully retrieved {Count} of {TotalCount} products for page {Page}", 
                    pagedResult.Count, pagedResult.TotalCount, pagedResult.Page);

                return new GetProductsResponse
                {
                    Products = productDtos,
                    TotalCount = pagedResult.TotalCount,
                    Page = pagedResult.Page,
                    PageSize = pagedResult.PageSize,
                    HasNextPage = pagedResult.HasNextPage,
                    HasPreviousPage = pagedResult.HasPreviousPage
                };
            }
            else
            {
                // Get all products (backward compatibility)
                var products = await _productRepository.GetAllAsync(cancellationToken);
                var productDtos = _mapper.Map<IEnumerable<GetProductResponse>>(products);

                _logger.LogOperationSuccess<Product>(logContext, "Successfully retrieved {Count} products", products.Count());

                return new GetProductsResponse
                {
                    Products = productDtos,
                    TotalCount = products.Count()
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogOperationError<Product>(logContext, ex, "Error retrieving products");
            throw;
        }
    }
}

/// <summary>
/// Handler for GetProductByIdQuery
/// </summary>
public class GetProductByIdQueryHandler : IQueryHandler<GetProductByIdQuery, GetProductResponse>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    private readonly ILoggingService _logger;

    public GetProductByIdQueryHandler(
        IProductRepository productRepository,
        IMapper mapper,
        ILoggingService logger)
    {
        _productRepository = productRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<GetProductResponse> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var logContext = LogContext.Create("GetProductById");
        
        try
        {
            _logger.LogOperationStart<Product>(logContext, "Retrieving product with ID: {ProductId}", request.Id);

            var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);

            if (product == null)
            {
                _logger.LogOperationWarning<Product>(logContext, "Product with ID {ProductId} not found", request.Id);
                throw new EntityNotFoundException(nameof(Product), request.Id);
            }

            _logger.LogOperationSuccess<Product>(logContext, "Successfully retrieved product with ID: {ProductId}", request.Id);

            return _mapper.Map<GetProductResponse>(product);
        }
        catch (Exception ex)
        {
            _logger.LogOperationError<Product>(logContext, ex, "Error retrieving product with ID: {ProductId}", request.Id);
            throw;
        }
    }
}

/// <summary>
/// Handler for GetProductsByProductCategoryIdQuery
/// </summary>
public class GetProductsByProductCategoryIdQueryHandler : IQueryHandler<GetProductsByProductCategoryIdQuery, GetProductsResponse>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    private readonly ILoggingService _logger;

    public GetProductsByProductCategoryIdQueryHandler(
        IProductRepository productRepository,
        IMapper mapper,
        ILoggingService logger)
    {
        _productRepository = productRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<GetProductsResponse> Handle(GetProductsByProductCategoryIdQuery request, CancellationToken cancellationToken)
    {
        var logContext = LogContext.Create("GetProductsByProductCategoryId");
        
        try
        {
            _logger.LogOperationStart<Product>(logContext, "Retrieving products for ProductCategory ID: {ProductCategoryId} with pagination: {UsePagination}", 
                request.ProductCategoryId, request.Pagination != null);

            if (request.Pagination != null)
            {
                // Use pagination
                var pagedResult = await _productRepository.GetPagedByProductCategoryIdAsync(request.ProductCategoryId, request.Pagination, cancellationToken);
                var productDtos = _mapper.Map<IEnumerable<GetProductResponse>>(pagedResult.Items);

                _logger.LogOperationSuccess<Product>(logContext, "Successfully retrieved {Count} of {TotalCount} products for ProductCategory ID: {ProductCategoryId}, page {Page}", 
                    pagedResult.Count, pagedResult.TotalCount, request.ProductCategoryId, pagedResult.Page);

                return new GetProductsResponse
                {
                    Products = productDtos,
                    TotalCount = pagedResult.TotalCount,
                    Page = pagedResult.Page,
                    PageSize = pagedResult.PageSize,
                    HasNextPage = pagedResult.HasNextPage,
                    HasPreviousPage = pagedResult.HasPreviousPage
                };
            }
            else
            {
                // Get all products for category (backward compatibility)
                var products = await _productRepository.GetByProductCategoryIdAsync(request.ProductCategoryId, cancellationToken);
                var productDtos = _mapper.Map<IEnumerable<GetProductResponse>>(products);

                _logger.LogOperationSuccess<Product>(logContext, "Successfully retrieved {Count} products for ProductCategory ID: {ProductCategoryId}", products.Count(), request.ProductCategoryId);

                return new GetProductsResponse
                {
                    Products = productDtos,
                    TotalCount = products.Count()
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogOperationError<Product>(logContext, ex, "Error retrieving products for ProductCategory ID: {ProductCategoryId}", request.ProductCategoryId);
            throw;
        }
    }
}