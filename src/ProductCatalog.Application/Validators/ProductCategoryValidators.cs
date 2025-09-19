using FluentValidation;
using ProductCatalog.Application.DTOs;

namespace ProductCatalog.Application.Validators;

/// <summary>
/// Validator interface for AddProductCategoryRequest
/// </summary>
public interface IAddProductCategoryRequestValidator : IValidator<AddProductCategoryRequest>
{
}

/// <summary>
/// Validator interface for UpdateProductCategoryRequest
/// </summary>
public interface IUpdateProductCategoryRequestValidator : IValidator<UpdateProductCategoryRequest>
{
}

/// <summary>
/// FluentValidation implementation for AddProductCategoryRequest to validate DTO-specific concerns
/// </summary>
public class AddProductCategoryRequestValidator : AbstractValidator<AddProductCategoryRequest>, IAddProductCategoryRequestValidator
{
    public AddProductCategoryRequestValidator()
    {
        // Only validate that required fields are provided for the API contract
        // Domain validation will be handled by value objects and entities
        RuleFor(x => x.ProductCategoryName)
            .NotEmpty()
            .WithMessage("ProductCategory name is required");
    }

    async Task<ValidationResult> IValidator<AddProductCategoryRequest>.ValidateAsync(AddProductCategoryRequest instance, CancellationToken cancellationToken)
    {
        var result = await base.ValidateAsync(instance, cancellationToken);
        var errors = result.Errors.Select(e => new ValidationError(e.PropertyName, e.ErrorMessage));
        return result.IsValid ? ValidationResult.Success() : ValidationResult.Failure(errors);
    }
}

/// <summary>
/// FluentValidation implementation for UpdateProductCategoryRequest to validate DTO-specific concerns
/// </summary>
public class UpdateProductCategoryRequestValidator : AbstractValidator<UpdateProductCategoryRequest>, IUpdateProductCategoryRequestValidator
{
    public UpdateProductCategoryRequestValidator()
    {
        // Only validate that required fields are provided for the API contract
        // Domain validation will be handled by value objects and entities
        RuleFor(x => x.ProductCategoryName)
            .NotEmpty()
            .WithMessage("ProductCategory name is required");
    }

    async Task<ValidationResult> IValidator<UpdateProductCategoryRequest>.ValidateAsync(UpdateProductCategoryRequest instance, CancellationToken cancellationToken)
    {
        var result = await base.ValidateAsync(instance, cancellationToken);
        var errors = result.Errors.Select(e => new ValidationError(e.PropertyName, e.ErrorMessage));
        return result.IsValid ? ValidationResult.Success() : ValidationResult.Failure(errors);
    }
}
