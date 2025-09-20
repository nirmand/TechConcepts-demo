using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Application.Commands;
using ProductCatalog.Application.DTOs;
using ProductCatalog.Application.Queries;
using ProductCatalog.Application.Validators;
using SharedKernel.Infrastructure.Logging;

namespace ProductCatalog.API.Controllers;

/// <summary>
/// API Controller for Product management
/// </summary>
[ApiController]
[Route("api/catalog/products")]
//[Authorize]
public class ProductsController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IAddProductRequestValidator _addProductValidator;
    private readonly IUpdateProductRequestValidator _updateProductValidator;
    private readonly ILoggingService _logger;
    private readonly string _userId = String.Empty;

    public ProductsController(
        IHttpContextAccessor httpContextAccessor,
        ISender sender,
        IAddProductRequestValidator addProductValidator,
        IUpdateProductRequestValidator updateProductValidator,
        ILoggingService logger)
    {
        _sender = sender;
        _addProductValidator = addProductValidator;
        _updateProductValidator = updateProductValidator;
        _logger = logger;
        _userId = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown";
    }

    /// <summary>
    /// Get all products
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<GetProductsResponse>> GetProducts()
    {
        _logger.LogInformation("GetProducts requested by user: {UserId}", _userId);
        
        var query = new GetAllProductsQuery();
        var result = await _sender.Send(query);
        
        _logger.LogInformation("GetProducts completed successfully, returned {Count} products", result.TotalCount);
        return Ok(result);
    }

    /// <summary>
    /// Get product by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<GetProductResponse>> GetProduct(int id)
    {
        _logger.LogInformation("GetProduct requested for ID: {ProductId} by user: {UserId}", id, _userId);
        
        var query = new GetProductByIdQuery(id);
        var result = await _sender.Send(query);
        
        _logger.LogInformation("GetProduct completed successfully for ID: {ProductId}", id);
        return Ok(result);
    }

    /// <summary>
    /// Get products by productCategory ID
    /// </summary>
    [HttpGet("by-productCategory/{productCategoryId}")]
    public async Task<ActionResult<GetProductsResponse>> GetProductsByProductCategory(int productCategoryId)
    {
        _logger.LogInformation("GetProductsByProductCategory requested for ProductCategory ID: {ProductCategoryId} by user: {UserId}", 
            productCategoryId, _userId);
        
        var query = new GetProductsByProductCategoryIdQuery(productCategoryId);
        var result = await _sender.Send(query);
        
        _logger.LogInformation("GetProductsByProductCategory completed successfully for ProductCategory ID: {ProductCategoryId}, returned {Count} products", 
            productCategoryId, result.TotalCount);
        return Ok(result);
    }

    /// <summary>
    /// Create a new product
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<GetProductResponse>> CreateProduct([FromBody] AddProductRequest request)
    {
        _logger.LogInformation("CreateProduct requested by user {UserId} with name: {ProductName} for ProductCategory: {ProductCategoryId}", 
            _userId, request.ProductName, request.ProductCategoryId);
        
        // Validate API contract (required fields, basic format)
        var validationResult = await _addProductValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("CreateProduct validation failed for user {UserId}, errors: {@ValidationErrors}", 
                _userId, validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
            return BadRequest(validationResult.Errors);
        }

        // Domain validation will be handled by command handler and entities
        var command = new CreateProductCommand(request.ProductName, request.ProductCategoryId, _userId);
        var result = await _sender.Send(command);
        
        _logger.LogInformation("Product created successfully with ID {ProductId} by user {UserId}", 
            result.Id, _userId);
        return CreatedAtAction(nameof(GetProduct), new { id = result.Id }, result);
    }

    /// <summary>
    /// Update an existing product
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<GetProductResponse>> UpdateProduct(int id, [FromBody] UpdateProductRequest request)
    {
        _logger.LogInformation("UpdateProduct requested for ID: {ProductId} by user {UserId} with name: {ProductName} for ProductCategory: {ProductCategoryId}", 
            id, _userId, request.ProductName, request.ProductCategoryId);
        
        // Validate API contract (required fields, basic format)
        var validationResult = await _updateProductValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("UpdateProduct validation failed for ID: {ProductId}, user {UserId}, errors: {@ValidationErrors}", 
                id, _userId, validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
            return BadRequest(validationResult.Errors);
        }

        // Domain validation will be handled by command handler and entities
        var command = new UpdateProductCommand(id, request.ProductName, request.ProductCategoryId, _userId);
        var result = await _sender.Send(command);
        
        _logger.LogInformation("Product updated successfully with ID {ProductId} by user {UserId}", 
            result.Id, _userId);
        return Ok(result);
    }

    /// <summary>
    /// Delete a product
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProduct(int id)
    {
        _logger.LogInformation("DeleteProduct requested for ID: {ProductId} by user {UserId}", 
            id, _userId);
            
        var command = new DeleteProductCommand(id);
        await _sender.Send(command);
        
        _logger.LogInformation("Product deleted successfully with ID {ProductId} by user {UserId}", 
            id, _userId);
        return NoContent();
    }
}
