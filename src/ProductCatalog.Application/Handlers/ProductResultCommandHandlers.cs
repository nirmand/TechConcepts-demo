using AutoMapper;
using SharedKernel.Application;
using SharedKernel.Exceptions;
using SharedKernel.Infrastructure.Logging;
using ProductCatalog.Application.Commands;
using ProductCatalog.Application.DTOs;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Handlers;

/// <summary>
/// Command to create a new product with Result pattern
/// </summary>
public class CreateProductResultCommand : ICommand<Result<GetProductResponse>>
{
    public string ProductName { get; }
    public int ProductCategoryId { get; }
    public string CreatedBy { get; }

    public CreateProductResultCommand(string productName, int productCategoryId, string userId)
    {
        ProductName = productName;
        ProductCategoryId = productCategoryId;
        CreatedBy = userId;
    }
}

/// <summary>
/// Command to update an existing product with Result pattern
/// </summary>
public class UpdateProductResultCommand : ICommand<Result<GetProductResponse>>
{
    public int Id { get; }
    public string ProductName { get; }
    public int ProductCategoryId { get; }
    public string ModifiedBy { get; }

    public UpdateProductResultCommand(int id, string productName, int productCategoryId, string userId)
    {
        Id = id;
        ProductName = productName;
        ProductCategoryId = productCategoryId;
        ModifiedBy = userId;
    }
}

/// <summary>
/// Handler for CreateProductResultCommand using Result pattern for better error handling
/// </summary>
public class CreateProductResultCommandHandler : ICommandHandler<CreateProductResultCommand, Result<GetProductResponse>>
{
    private readonly IProductRepository _productRepository;
    private readonly IProductCategoryRepository _productCategoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILoggingService _logger;

    public CreateProductResultCommandHandler(
        IProductRepository productRepository,
        IProductCategoryRepository productCategoryRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILoggingService logger)
    {
        _productRepository = productRepository;
        _productCategoryRepository = productCategoryRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<GetProductResponse>> Handle(CreateProductResultCommand request, CancellationToken cancellationToken)
    {
        var logContext = LogContext.Create("CreateProductResult");
        
        try
        {
            _logger.LogOperationStart<Product>(logContext, "Creating product with name: {ProductName} for productCategory: {ProductCategoryId}", 
                request.ProductName, request.ProductCategoryId);

            // Validate ProductCategory exists
            var productCategory = await _productCategoryRepository.GetByIdAsync(request.ProductCategoryId, cancellationToken);
            if (productCategory == null)
            {
                return Result<GetProductResponse>.Failure($"ProductCategory with ID {request.ProductCategoryId} not found");
            }

            // Check for duplicate name within the same productCategory
            if (await _productRepository.ExistsByNameAndProductCategoryAsync(request.ProductName, request.ProductCategoryId, cancellationToken))
            {
                return Result<GetProductResponse>.Failure($"Product with name '{request.ProductName}' already exists in this category");
            }

            // Create domain entity using Result pattern
            var productResult = Product.TryCreate(request.ProductName, request.ProductCategoryId);
            if (productResult.IsFailure)
            {
                return Result<GetProductResponse>.Failure(productResult.Error);
            }

            var product = productResult.Value!;
            product.CreatedBy = request.CreatedBy;

            // Save to repository
            var createdProduct = await _productRepository.AddAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogOperationSuccess<Product>(logContext, "Successfully created product with ID: {ProductId}", createdProduct.Id);

            // Map to response DTO
            var response = _mapper.Map<GetProductResponse>(createdProduct);
            return Result<GetProductResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogOperationError<Product>(logContext, ex, "Error creating product");
            return Result<GetProductResponse>.Failure($"An error occurred while creating the product: {ex.Message}");
        }
    }
}

/// <summary>
/// Handler for UpdateProductResultCommand using Result pattern for better error handling
/// </summary>
public class UpdateProductResultCommandHandler : ICommandHandler<UpdateProductResultCommand, Result<GetProductResponse>>
{
    private readonly IProductRepository _productRepository;
    private readonly IProductCategoryRepository _productCategoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILoggingService _logger;

    public UpdateProductResultCommandHandler(
        IProductRepository productRepository,
        IProductCategoryRepository productCategoryRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILoggingService logger)
    {
        _productRepository = productRepository;
        _productCategoryRepository = productCategoryRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<GetProductResponse>> Handle(UpdateProductResultCommand request, CancellationToken cancellationToken)
    {
        var logContext = LogContext.Create("UpdateProductResult");
        
        try
        {
            _logger.LogOperationStart<Product>(logContext, "Updating product with ID: {ProductId}", request.Id);

            // Get existing product
            var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);
            if (product == null)
            {
                return Result<GetProductResponse>.Failure($"Product with ID {request.Id} not found");
            }

            // Check if productCategory exists
            if (!await _productCategoryRepository.ExistsAsync(request.ProductCategoryId, cancellationToken))
            {
                return Result<GetProductResponse>.Failure($"ProductCategory with ID {request.ProductCategoryId} not found");
            }

            // Check for duplicate name within the same productCategory (excluding current product)
            if (await _productRepository.ExistsByNameAndProductCategoryAsync(request.ProductName, request.ProductCategoryId, request.Id, cancellationToken))
            {
                return Result<GetProductResponse>.Failure($"Product with name '{request.ProductName}' already exists in this category");
            }

            // Validate the new product name using TryCreate from ProductName value object
            var productNameResult = ProductCatalog.Domain.ValueObjects.ProductName.TryCreate(request.ProductName);
            if (productNameResult.IsFailure)
            {
                return Result<GetProductResponse>.Failure(productNameResult.Error);
            }

            // Update domain entity
            product.UpdateProductName(request.ProductName);
            product.ModifiedBy = request.ModifiedBy;

            // Save changes
            var updatedProduct = await _productRepository.UpdateAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogOperationSuccess<Product>(logContext, "Successfully updated product with ID: {ProductId}", updatedProduct.Id);

            // Map to response DTO
            var response = _mapper.Map<GetProductResponse>(updatedProduct);
            return Result<GetProductResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogOperationError<Product>(logContext, ex, "Error updating product");
            return Result<GetProductResponse>.Failure($"An error occurred while updating the product: {ex.Message}");
        }
    }
}