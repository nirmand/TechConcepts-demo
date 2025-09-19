using SharedKernel.Domain;
using SharedKernel.Application;
using SharedKernel.Exceptions;
using ProductCatalog.Domain.Events;
using ProductCatalog.Domain.ValueObjects;

namespace ProductCatalog.Domain.Entities;

/// <summary>
/// ProductCategory aggregate root representing a learning productCategory
/// </summary>
public class ProductCategory : AuditableEntity
{
    private readonly List<Product> _products = new();

    public ProductCategoryName ProductCategoryName { get; private set; } = ProductCategoryName.Create("Default");
    public IReadOnlyCollection<Product> Products => _products.AsReadOnly();

    // Private constructor for EF Core
    private ProductCategory() { }

    /// <summary>
    /// Creates a new ProductCategory using Result pattern for better error handling
    /// </summary>
    public static Result<ProductCategory> TryCreate(string productCategoryName)
    {
        var productCategoryNameResult = ProductCategoryName.TryCreate(productCategoryName);
        if (productCategoryNameResult.IsFailure)
        {
            return Result<ProductCategory>.Failure(productCategoryNameResult.Error);
        }

        var productCategory = new ProductCategory();
        productCategory.ProductCategoryName = productCategoryNameResult.Value!;
        productCategory.AddDomainEvent(new ProductCategoryCreatedEvent(productCategory.Id, productCategory.ProductCategoryName.Value));
        return Result<ProductCategory>.Success(productCategory);
    }

    public ProductCategory(string productCategoryName)
    {
        ProductCategoryName = ProductCategoryName.Create(productCategoryName);
        AddDomainEvent(new ProductCategoryCreatedEvent(Id, ProductCategoryName.Value));
    }

    public void UpdateProductCategoryName(string productCategoryName)
    {
        var productCategoryNameResult = ProductCategoryName.TryCreate(productCategoryName);
        if (productCategoryNameResult.IsFailure)
        {
            throw new DomainValidationException(productCategoryNameResult.Error);
        }

        var oldName = ProductCategoryName.Value;
        ProductCategoryName = productCategoryNameResult.Value!;
        AddDomainEvent(new ProductCategoryUpdatedEvent(Id, oldName, ProductCategoryName.Value));
    }

    public Product AddProduct(string productName)
    {
        if (_products.Any(t => t.ProductName.Value.Equals(productName, StringComparison.OrdinalIgnoreCase)))
        {
            throw new DuplicateEntityException(nameof(Product), nameof(Product.ProductName), productName);
        }

        var productResult = Product.TryCreate(productName, Id);
        if (productResult.IsFailure)
        {
            throw new DomainValidationException(productResult.Error);
        }

        var product = productResult.Value!;
        _products.Add(product);
        AddDomainEvent(new ProductAddedToProductCategoryEvent(Id, product.Id, productName));
        return product;
    }

    public void RemoveProduct(int productId)
    {
        var product = _products.FirstOrDefault(t => t.Id == productId);
        if (product == null)
        {
            throw new EntityNotFoundException(nameof(Product), productId);
        }

        _products.Remove(product);
        AddDomainEvent(new ProductRemovedFromProductCategoryEvent(Id, productId, product.ProductName.Value));
    }


}
