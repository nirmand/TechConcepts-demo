using SharedKernel.Application;
using ProductCatalog.Application.DTOs;

namespace ProductCatalog.Application.Commands;

/// <summary>
/// Command to create a new product
/// </summary>
public class CreateProductCommand : ICommand<GetProductResponse>
{
    public string ProductName { get; }
    public int ProductCategoryId { get; }

    public string CreatedBy { get; }

    public CreateProductCommand(string productName, int productCategoryId, string userId)
    {
        ProductName = productName;
        ProductCategoryId = productCategoryId;
        CreatedBy = userId;
    }
}

/// <summary>
/// Command to update an existing product
/// </summary>
public class UpdateProductCommand : ICommand<GetProductResponse>
{
    public int Id { get; }
    public string ProductName { get; }
    public int ProductCategoryId { get; }
    public string ModifiedBy { get; }

    public UpdateProductCommand(int id, string productName, int productCategoryId, string userId)
    {
        Id = id;
        ProductName = productName;
        ProductCategoryId = productCategoryId;
        ModifiedBy = userId;
    }
}

/// <summary>
/// Command to delete a product
/// </summary>
public class DeleteProductCommand : ICommand
{
    public int Id { get; }

    public DeleteProductCommand(int id)
    {
        Id = id;
    }
}
