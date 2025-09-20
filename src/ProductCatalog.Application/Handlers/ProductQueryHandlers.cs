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

    public GetAllProductsQueryHandler(
        IProductRepository productRepository,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<GetProductsResponse> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAllAsync(cancellationToken);
        var productDtos = _mapper.Map<IEnumerable<GetProductResponse>>(products);

        return new GetProductsResponse
        {
            Products = productDtos,
            TotalCount = products.Count()
        };
    }
}

/// <summary>
/// Handler for GetProductByIdQuery
/// </summary>
public class GetProductByIdQueryHandler : IQueryHandler<GetProductByIdQuery, GetProductResponse>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductByIdQueryHandler(
        IProductRepository productRepository,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<GetProductResponse> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);

        if (product == null)
        {
            throw new EntityNotFoundException(nameof(Product), request.Id);
        }

        return _mapper.Map<GetProductResponse>(product);
    }
}

/// <summary>
/// Handler for GetProductsByProductCategoryIdQuery
/// </summary>
public class GetProductsByProductCategoryIdQueryHandler : IQueryHandler<GetProductsByProductCategoryIdQuery, GetProductsResponse>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductsByProductCategoryIdQueryHandler(
        IProductRepository productRepository,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<GetProductsResponse> Handle(GetProductsByProductCategoryIdQuery request, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetByProductCategoryIdAsync(request.ProductCategoryId, cancellationToken);
        var productDtos = _mapper.Map<IEnumerable<GetProductResponse>>(products);

        return new GetProductsResponse
        {
            Products = productDtos,
            TotalCount = products.Count()
        };
    }
}