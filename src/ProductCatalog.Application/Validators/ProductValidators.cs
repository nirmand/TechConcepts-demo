using FluentValidation;
using ProductCatalog.Application.DTOs;

namespace ProductCatalog.Application.Validators;

/// <summary>
/// Validator interface for AddProductRequest
/// </summary>
public interface IAddProductRequestValidator : IValidator<AddProductRequest>
{
}

/// <summary>
/// Validator interface for UpdateProductRequest
/// </summary>
public interface IUpdateProductRequestValidator : IValidator<UpdateProductRequest>
{
}

/// <summary>
/// FluentValidation implementation for AddProductRequest
/// Only validates DTO-specific concerns, not domain business rules
/// </summary>
public class AddProductRequestValidator : AbstractValidator<AddProductRequest>, IAddProductRequestValidator
{
    public AddProductRequestValidator()
    {
        // Only validate that required fields are provided for the API contract
        // Domain validation will be handled by value objects and entities
        RuleFor(x => x.ProductName)
            .NotEmpty()
            .WithMessage("Product name is required");

        RuleFor(x => x.ProductCategoryId)
            .GreaterThan(0)
            .WithMessage("ProductCategory ID must be greater than 0");
    }

    async Task<ValidationResult> IValidator<AddProductRequest>.ValidateAsync(AddProductRequest instance, CancellationToken cancellationToken)
    {
        var result = await base.ValidateAsync(instance, cancellationToken);
        var errors = result.Errors.Select(e => new ValidationError(e.PropertyName, e.ErrorMessage));
        return result.IsValid ? ValidationResult.Success() : ValidationResult.Failure(errors);
    }
}

/// <summary>
/// FluentValidation implementation for UpdateProductRequest
/// Only validates DTO-specific concerns, not domain business rules
/// </summary>
public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>, IUpdateProductRequestValidator
{
    public UpdateProductRequestValidator()
    {
        // Only validate that required fields are provided for the API contract
        // Domain validation will be handled by value objects and entities
        RuleFor(x => x.ProductName)
            .NotEmpty()
            .WithMessage("Product name is required");

        RuleFor(x => x.ProductCategoryId)
            .GreaterThan(0)
            .WithMessage("ProductCategory ID must be greater than 0");
    }

    async Task<ValidationResult> IValidator<UpdateProductRequest>.ValidateAsync(UpdateProductRequest instance, CancellationToken cancellationToken)
    {
        var result = await base.ValidateAsync(instance, cancellationToken);
        var errors = result.Errors.Select(e => new ValidationError(e.PropertyName, e.ErrorMessage));
        return result.IsValid ? ValidationResult.Success() : ValidationResult.Failure(errors);
    }
}
