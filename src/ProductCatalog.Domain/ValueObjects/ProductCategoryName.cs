using SharedKernel.Exceptions;
using SharedKernel.Application;

namespace ProductCatalog.Domain.ValueObjects;

/// <summary>
/// Value object representing a productCategory name with validation rules
/// </summary>
public class ProductCategoryName : ValueObject
{
    public const int MaxLength = 200;
    private static readonly char[] InvalidCharacters = { '>', '<', '&', '"', '\'' };

    public string Value { get; private set; }

    private ProductCategoryName(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a new ProductCategoryName with validation
    /// </summary>
    /// <param name="value">The productCategory name value</param>
    /// <returns>A valid ProductCategoryName instance</returns>
    /// <exception cref="DomainValidationException">Thrown when validation fails</exception>
    /// <remarks>
    /// Use this method when you want exceptions to be thrown on validation failures.
    /// Prefer TryCreate() in application services and domain entities for better error handling.
    /// This method is appropriate for: property initialization, EF Core conversions, and internal domain logic.
    /// </remarks>
    public static ProductCategoryName Create(string value)
    {
        ValidateProductCategoryName(value);
        return new ProductCategoryName(value.Trim());
    }

    /// <summary>
    /// Validates a productCategory name value
    /// </summary>
    /// <param name="value">The value to validate</param>
    /// <exception cref="DomainValidationException">Thrown when validation fails</exception>
    private static void ValidateProductCategoryName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException("ProductCategory name cannot be empty");
        }

        if (value.Length > MaxLength)
        {
            throw new DomainValidationException("ProductCategory name cannot exceed {0} characters", MaxLength);
        }

        if (ContainsInvalidCharacters(value))
        {
            throw new DomainValidationException("ProductCategory name contains invalid characters");
        }
    }

    /// <summary>
    /// Checks if the value contains invalid characters
    /// </summary>
    private static bool ContainsInvalidCharacters(string input)
    {
        return input.Any(c => InvalidCharacters.Contains(c));
    }

    /// <summary>
    /// Tries to create a ProductCategoryName using the Result pattern
    /// </summary>
    /// <param name="value">The productCategory name value</param>
    /// <returns>Result containing ProductCategoryName if successful, or error message if failed</returns>
    /// <remarks>
    /// Use this method in application services, command handlers, and domain entity update methods.
    /// This follows DDD best practices by returning Result&lt;T&gt; instead of throwing exceptions,
    /// providing better control flow and cleaner error handling in business operations.
    /// </remarks>
    public static Result<ProductCategoryName> TryCreate(string value)
    {
        try
        {
            var productCategoryName = Create(value);
            return Result<ProductCategoryName>.Success(productCategoryName);
        }
        catch (DomainValidationException ex)
        {
            return Result<ProductCategoryName>.Failure(ex.Message);
        }
    }

    /// <summary>
    /// Implicit conversion from ProductCategoryName to string
    /// </summary>
    public static implicit operator string(ProductCategoryName productCategoryName)
    {
        return productCategoryName.Value;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString()
    {
        return Value;
    }
}
