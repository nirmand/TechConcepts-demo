using SharedKernel.Domain;
using SharedKernel.Application;
using SharedKernel.Exceptions;
using ProductCatalog.Domain.Events;
using ProductCatalog.Domain.ValueObjects;

namespace ProductCatalog.Domain.Entities;

/// <summary>
/// Product entity representing a learning product within a productCategory
/// </summary>
public class Product : AuditableEntity
{
    public ProductName ProductName { get; private set; } = ProductName.Create("Default");
    public int ProductCategoryId { get; private set; }

    // Navigation property
    public ProductCategory ProductCategory { get; private set; } = null!;

    // Private constructor for EF Core
    private Product() { }

    /// <summary>
    /// Creates a new Product using Result pattern for better error handling
    /// </summary>
    public static Result<Product> TryCreate(string productName, int productCategoryId)
    {
        var productNameResult = ProductName.TryCreate(productName);
        if (productNameResult.IsFailure)
        {
            return Result<Product>.Failure(productNameResult.Error);
        }

        var product = new Product();
        product.ProductName = productNameResult.Value!;
        product.ProductCategoryId = productCategoryId;
        product.AddDomainEvent(new ProductCreatedEvent(product.Id, product.ProductName.Value, productCategoryId));
        return Result<Product>.Success(product);
    }

    public Product(string productName, int productCategoryId)
    {
        ProductName = ProductName.Create(productName);
        ProductCategoryId = productCategoryId;
        AddDomainEvent(new ProductCreatedEvent(Id, ProductName.Value, productCategoryId));
    }

    public void UpdateProductName(string productName)
    {
        var productNameResult = ProductName.TryCreate(productName);
        if (productNameResult.IsFailure)
        {
            throw new DomainValidationException(productNameResult.Error);
        }

        var oldName = ProductName.Value;
        ProductName = productNameResult.Value!;
        AddDomainEvent(new ProductUpdatedEvent(Id, oldName, ProductName.Value));
    }

    public void UpdateProductCategory(int productCategoryId)
    {
        ProductCategoryId = productCategoryId;
        AddDomainEvent(new ProductUpdatedEvent(Id, ProductName.Value, ProductName.Value));
    }
}
