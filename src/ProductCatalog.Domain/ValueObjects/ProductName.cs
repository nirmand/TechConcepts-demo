using SharedKernel.Exceptions;
using SharedKernel.Application;

namespace ProductCatalog.Domain.ValueObjects;

/// <summary>
/// Value object representing a product name with validation rules
/// </summary>
public class ProductName : ValueObject
{
    public const int MaxLength = 200;
    private static readonly char[] InvalidCharacters = { '>', '<', '&', '"', '\'' };

    public string Value { get; private set; }

    private ProductName(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a new ProductName with validation
    /// </summary>
    /// <param name="value">The product name value</param>
    /// <returns>A valid ProductName instance</returns>
    /// <exception cref="DomainValidationException">Thrown when validation fails</exception>
    /// <remarks>
    /// Use this method when you want exceptions to be thrown on validation failures.
    /// Prefer TryCreate() in application services and domain entities for better error handling.
    /// This method is appropriate for: property initialization, EF Core conversions, and internal domain logic.
    /// </remarks>
    public static ProductName Create(string value)
    {
        ValidateProductName(value);
        return new ProductName(value.Trim());
    }

    /// <summary>
    /// Validates a product name value
    /// </summary>
    /// <param name="value">The value to validate</param>
    /// <exception cref="DomainValidationException">Thrown when validation fails</exception>
    private static void ValidateProductName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException("Product name cannot be empty");
        }

        if (value.Length > MaxLength)
        {
            throw new DomainValidationException("Product name cannot exceed {0} characters", MaxLength);
        }

        if (ContainsInvalidCharacters(value))
        {
            throw new DomainValidationException("Product name contains invalid characters");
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
    /// Tries to create a ProductName using the Result pattern
    /// </summary>
    /// <param name="value">The product name value</param>
    /// <returns>Result containing ProductName if successful, or error message if failed</returns>
    /// <remarks>
    /// Use this method in application services, command handlers, and domain entity update methods.
    /// This follows DDD best practices by returning Result&lt;T&gt; instead of throwing exceptions,
    /// providing better control flow and cleaner error handling in business operations.
    /// </remarks>
    public static Result<ProductName> TryCreate(string value)
    {
        try
        {
            var productName = Create(value);
            return Result<ProductName>.Success(productName);
        }
        catch (DomainValidationException ex)
        {
            return Result<ProductName>.Failure(ex.Message);
        }
    }

    /// <summary>
    /// Implicit conversion from ProductName to string
    /// </summary>
    public static implicit operator string(ProductName productName)
    {
        return productName.Value;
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
