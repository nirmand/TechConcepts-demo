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
/// API Controller for ProductCategory management
/// </summary>
[ApiController]
//[Authorize(Roles = "Admin")]
[Route("api/catalog/productCategories")]
public class ProductCategoriesController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IAddProductCategoryRequestValidator _addProductCategoryValidator;
    private readonly IUpdateProductCategoryRequestValidator _updateProductCategoryValidator;
    private readonly ILoggingService _logger;
    private readonly string _userId = String.Empty;
    
    public ProductCategoriesController(
        IHttpContextAccessor httpContextAccessor,
        ISender sender,
        IAddProductCategoryRequestValidator addProductCategoryValidator,
        IUpdateProductCategoryRequestValidator updateProductCategoryValidator,
        ILoggingService logger)
    {
        _sender = sender;
        _addProductCategoryValidator = addProductCategoryValidator;
        _updateProductCategoryValidator = updateProductCategoryValidator;
        _logger = logger;
        _userId = httpContextAccessor.HttpContext?.User.FindFirstValue("http://schemas.microsoft.com/identity/claims/objectidentifier") ?? "unknown";
    }

    /// <summary>
    /// Get all productCategories
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<GetProductCategoriesResponse>> GetProductCategories([FromQuery] bool includeProducts = false)
    {
        _logger.LogInformation("GetProductCategories requested with IncludeProducts: {IncludeProducts}, User: {UserId}", 
            includeProducts, _userId);
            
        var query = new GetAllProductCategoriesQuery(includeProducts);
        var result = await _sender.Send(query);
        
        _logger.LogInformation("GetProductCategories completed successfully, returned {Count} categories", result.TotalCount);
        return Ok(result);
    }

    /// <summary>
    /// Get productCategory by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<GetProductCategoryResponse>> GetProductCategory(int id, [FromQuery] bool includeProducts = false)
    {
        _logger.LogInformation("GetProductCategory requested for ID: {ProductCategoryId}, IncludeProducts: {IncludeProducts}, User: {UserId}", 
            id, includeProducts, _userId);
            
        var query = new GetProductCategoryByIdQuery(id, includeProducts);
        var result = await _sender.Send(query);
        
        _logger.LogInformation("GetProductCategory completed successfully for ID: {ProductCategoryId}", id);
        return Ok(result);
    }

    /// <summary>
    /// Create a new productCategory
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<GetProductCategoryResponse>> CreateProductCategory([FromBody] AddProductCategoryRequest request)
    {
        _logger.LogInformation("CreateProductCategory requested by user {UserId} with name: {ProductCategoryName}", 
            _userId, request.ProductCategoryName);
            
        // Validate API contract (required fields, basic format)
        var validationResult = await _addProductCategoryValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("CreateProductCategory validation failed for user {UserId}, errors: {@ValidationErrors}", 
                _userId, validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
            return BadRequest(validationResult.Errors);
        }

        // Domain validation will be handled by command handler and entities
        var command = new CreateProductCategoryCommand(request.ProductCategoryName, _userId);
        var result = await _sender.Send(command);
        
        _logger.LogInformation("ProductCategory created successfully with ID {ProductCategoryId} by user {UserId}", 
            result.Id, _userId);
        return CreatedAtAction(nameof(GetProductCategory), new { id = result.Id }, result);
    }

    /// <summary>
    /// Update an existing productCategory
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<GetProductCategoryResponse>> UpdateProductCategory(int id, [FromBody] UpdateProductCategoryRequest request)
    {
        _logger.LogInformation("UpdateProductCategory requested for ID: {ProductCategoryId} by user {UserId} with name: {ProductCategoryName}", 
            id, _userId, request.ProductCategoryName);
            
        // Validate API contract (required fields, basic format)
        var validationResult = await _updateProductCategoryValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("UpdateProductCategory validation failed for ID: {ProductCategoryId}, user {UserId}, errors: {@ValidationErrors}", 
                id, _userId, validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
            return BadRequest(validationResult.Errors);
        }

        // Domain validation will be handled by command handler and entities
        var command = new UpdateProductCategoryCommand(id, request.ProductCategoryName, _userId);
        var result = await _sender.Send(command);
        
        _logger.LogInformation("ProductCategory updated successfully with ID {ProductCategoryId} by user {UserId}", 
            result.Id, _userId);
        return Ok(result);
    }

    /// <summary>
    /// Delete a productCategory
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProductCategory(int id)
    {
        _logger.LogInformation("DeleteProductCategory requested for ID: {ProductCategoryId} by user {UserId}", 
            id, _userId);
            
        var command = new DeleteProductCategoryCommand(id);
        await _sender.Send(command);
        
        _logger.LogInformation("ProductCategory deleted successfully with ID {ProductCategoryId} by user {UserId}", 
            id, _userId);
        return NoContent();
    }
}
