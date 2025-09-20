using AutoMapper;
using SharedKernel.Application;
using SharedKernel.Exceptions;
using SharedKernel.Infrastructure.Logging;
using ProductCatalog.Application.Commands;
using ProductCatalog.Application.DTOs;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Repositories;
using ProductCatalog.Domain.Services;

namespace ProductCatalog.Application.Handlers;

/// <summary>
/// Handler for CreateProductCommand
/// </summary>
public class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, GetProductResponse>
{
    private readonly IProductRepository _productRepository;
    private readonly IProductCategoryRepository _productCategoryRepository;
    private readonly IProductCatalogDomainService _domainService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILoggingService _logger;

    public CreateProductCommandHandler(
        IProductRepository productRepository,
        IProductCategoryRepository productCategoryRepository,
        IProductCatalogDomainService domainService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILoggingService logger)
    {
        _productRepository = productRepository;
        _productCategoryRepository = productCategoryRepository;
        _domainService = domainService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<GetProductResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var logContext = LogContext.Create("CreateProduct");
        
        try
        {
            _logger.LogOperationStart<Product>(logContext, "Creating product with name: {ProductName} for productCategory: {ProductCategoryId}", 
                request.ProductName, request.ProductCategoryId);

            // Validate ProductCategory exists
            var productCategory = await _productCategoryRepository.GetByIdAsync(request.ProductCategoryId, cancellationToken);
            if (productCategory == null)
            {
                throw new EntityNotFoundException(nameof(ProductCategory), request.ProductCategoryId);
            }

            // Check for duplicate name within the same productCategory
            var existingProduct = await _productRepository.GetByNameAndProductCategoryAsync(request.ProductName, request.ProductCategoryId, cancellationToken);
            if (existingProduct != null)
            {
                throw new DuplicateEntityException(nameof(Product), nameof(Product.ProductName), request.ProductName);
            }

            // Create domain entity using factory method with validation
            var productResult = Product.TryCreate(request.ProductName, request.ProductCategoryId);
            if (productResult.IsFailure)
            {
                throw new DomainValidationException(productResult.Error);
            }

            var product = productResult.Value!;
            product.CreatedBy = request.CreatedBy;

            // Save to repository
            var createdProduct = await _productRepository.AddAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogOperationSuccess<Product>(logContext, "Successfully created product with ID: {ProductId}", createdProduct.Id);

            // Map to response DTO
            return _mapper.Map<GetProductResponse>(createdProduct);
        }
        catch (Exception ex)
        {
            _logger.LogOperationError<Product>(logContext, ex, "Error creating product");
            throw;
        }
    }
}

/// <summary>
/// Handler for UpdateProductCommand
/// </summary>
public class UpdateProductCommandHandler : ICommandHandler<UpdateProductCommand, GetProductResponse>
{
    private readonly IProductRepository _productRepository;
    private readonly IProductCategoryRepository _productCategoryRepository;
    private readonly IProductCatalogDomainService _domainService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILoggingService _logger;

    public UpdateProductCommandHandler(
        IProductRepository productRepository,
        IProductCategoryRepository productCategoryRepository,
        IProductCatalogDomainService domainService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILoggingService logger)
    {
        _productRepository = productRepository;
        _productCategoryRepository = productCategoryRepository;
        _domainService = domainService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<GetProductResponse> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var logContext = LogContext.Create("UpdateProduct");
        
        try
        {
            _logger.LogOperationStart<Product>(logContext, "Updating product with ID: {ProductId}", request.Id);

            // Get existing product and check if it exists
            var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);
            if (product == null)
            {
                throw new EntityNotFoundException(nameof(Product), request.Id);
            }

            // Check if productCategory exists
            var productCategory = await _productCategoryRepository.GetByIdAsync(request.ProductCategoryId, cancellationToken);
            if (productCategory == null)
            {
                throw new EntityNotFoundException(nameof(ProductCategory), request.ProductCategoryId);
            }

            // Update domain entity - domain validation is handled in the entity method
            product.UpdateProductName(request.ProductName);
            product.ModifiedBy = request.ModifiedBy;
            
            // Update category if changed - use domain service for complex business operation
            if (product.ProductCategoryId != request.ProductCategoryId)
            {
                var transferResult = await _domainService.TransferProductToCategoryAsync(product.Id, request.ProductCategoryId, cancellationToken);
                if (transferResult.IsFailure)
                {
                    throw new DomainValidationException(transferResult.Error);
                }
                product = transferResult.Value!;
            }
            else
            {
                // Check for duplicate name within the same productCategory (excluding current product)
                var existingProduct = await _productRepository.GetByNameAndProductCategoryAsync(request.ProductName, request.ProductCategoryId, cancellationToken);
                if (existingProduct != null && existingProduct.Id != request.Id)
                {
                    throw new DuplicateEntityException(nameof(Product), nameof(Product.ProductName), request.ProductName);
                }
            }

            // Save changes
            var updatedProduct = await _productRepository.UpdateAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogOperationSuccess<Product>(logContext, "Successfully updated product with ID: {ProductId}", updatedProduct.Id);

            // Map to response DTO
            return _mapper.Map<GetProductResponse>(updatedProduct);
        }
        catch (Exception ex)
        {
            _logger.LogOperationError<Product>(logContext, ex, "Error updating product");
            throw;
        }
    }
}

/// <summary>
/// Handler for DeleteProductCommand
/// </summary>
public class DeleteProductCommandHandler : ICommandHandler<DeleteProductCommand>
{
    private readonly IProductRepository _productRepository;
    private readonly IProductCatalogDomainService _domainService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILoggingService _logger;

    public DeleteProductCommandHandler(
        IProductRepository productRepository,
        IProductCatalogDomainService domainService,
        IUnitOfWork unitOfWork,
        ILoggingService logger)
    {
        _productRepository = productRepository;
        _domainService = domainService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var logContext = LogContext.Create("DeleteProduct");
        
        try
        {
            _logger.LogOperationStart<Product>(logContext, "Deleting product with ID: {ProductId}", request.Id);

            // Check if product exists
            var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);
            if (product == null)
            {
                throw new EntityNotFoundException(nameof(Product), request.Id);
            }

            // Delete product
            await _productRepository.DeleteAsync(request.Id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogOperationSuccess<Product>(logContext, "Successfully deleted product with ID: {ProductId}", request.Id);
        }
        catch (Exception ex)
        {
            _logger.LogOperationError<Product>(logContext, ex, "Error deleting product");
            throw;
        }
    }
}
