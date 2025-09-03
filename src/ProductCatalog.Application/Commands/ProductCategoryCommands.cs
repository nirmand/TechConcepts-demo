using SharedKernel.Application;
using ProductCatalog.Application.DTOs;

namespace ProductCatalog.Application.Commands;

/// <summary>
/// Command to create a new productCategory
/// </summary>
public class CreateProductCategoryCommand : ICommand<GetProductCategoryResponse>
{
    public string ProductCategoryName { get; }
    public string CreatedBy { get; }

    public CreateProductCategoryCommand(string productCategoryName, string userId)
    {
        ProductCategoryName = productCategoryName;
        CreatedBy = userId;
    }
}

/// <summary>
/// Command to update an existing productCategory
/// </summary>
public class UpdateProductCategoryCommand : ICommand<GetProductCategoryResponse>
{
    public int Id { get; }
    public string ProductCategoryName { get; }
    public string ModifiedBy { get; }

    public UpdateProductCategoryCommand(int id, string productCategoryName, string userId)
    {
        Id = id;
        ProductCategoryName = productCategoryName;
        ModifiedBy = userId;
    }
}

/// <summary>
/// Command to delete a productCategory
/// </summary>
public class DeleteProductCategoryCommand : ICommand
{
    public int Id { get; }

    public DeleteProductCategoryCommand(int id)
    {
        Id = id;
    }
}
