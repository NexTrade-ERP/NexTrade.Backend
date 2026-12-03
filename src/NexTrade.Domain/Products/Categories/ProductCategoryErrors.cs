using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Products.Categories;

public static class ProductCategoryErrors
{
    public static Error NameRequired =>
        Error.Validation("ProductCategory_Name_Required", "Category name is required.");

    public static Error DuplicateName =>
        Error.Conflict("ProductCategory_Duplicate_Name", "A product category with this name already exists.");

    public static Error HasActiveProducts =>
        Error.Conflict("ProductCategory_Has_Active_Products", "Cannot deactivate a category that still has active products.");

    public static Error NotFound =>
        Error.NotFound("ProductCategory_Not_Found", "Product category was not found.");
}