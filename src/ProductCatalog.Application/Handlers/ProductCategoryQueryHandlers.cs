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

    public GetAllProductCategoriesQueryHandler(
        IProductCategoryRepository productCategoryRepository,
        IMapper mapper)
    {
        _productCategoryRepository = productCategoryRepository;
        _mapper = mapper;
    }

    public async Task<GetProductCategoriesResponse> Handle(GetAllProductCategoriesQuery request, CancellationToken cancellationToken)
    {
        var productCategories = request.IncludeProducts
            ? await _productCategoryRepository.GetProductCategoriesWithProductsAsync(cancellationToken)
            : await _productCategoryRepository.GetAllAsync(cancellationToken);

        var productCategoryDtos = _mapper.Map<IEnumerable<GetProductCategoryResponse>>(productCategories);

        return new GetProductCategoriesResponse
        {
            ProductCategories = productCategoryDtos,
            TotalCount = productCategories.Count()
        };
    }
}

/// <summary>
/// Handler for GetProductCategoryByIdQuery
/// </summary>
public class GetProductCategoryByIdQueryHandler : IQueryHandler<GetProductCategoryByIdQuery, GetProductCategoryResponse>
{
    private readonly IProductCategoryRepository _productCategoryRepository;
    private readonly IMapper _mapper;

    public GetProductCategoryByIdQueryHandler(
        IProductCategoryRepository productCategoryRepository,
        IMapper mapper)
    {
        _productCategoryRepository = productCategoryRepository;
        _mapper = mapper;
    }

    public async Task<GetProductCategoryResponse> Handle(GetProductCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var productCategory = await _productCategoryRepository.GetByIdAsync(request.Id, cancellationToken);

        if (productCategory == null)
        {
            throw new EntityNotFoundException(nameof(ProductCategory), request.Id);
        }

        return _mapper.Map<GetProductCategoryResponse>(productCategory);
    }
}