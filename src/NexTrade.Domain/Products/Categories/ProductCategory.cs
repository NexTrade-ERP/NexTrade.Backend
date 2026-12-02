using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;
using NexTrade.Domain.Products.Catalog;

namespace NexTrade.Domain.Products.Categories;

public sealed class ProductCategory : AuditableEntity
{
    public string? Name { get; private set; }
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }

    private readonly List<Product> _products = [];
    public IEnumerable<Product> Products => _products.AsReadOnly();

    private ProductCategory() { }

    private ProductCategory(Guid id, string name, string? description, bool isActive)
        : base(id)
    {
        Name = name;
        Description = description;
        IsActive = isActive;
    }

    public static Result<ProductCategory> Create(Guid id, string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return ProductCategoryErrors.NameRequired;
        }

        return new ProductCategory(id, name.Trim(), description?.Trim(), isActive: true);
    }

    public Result<Updated> Update(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return ProductCategoryErrors.NameRequired;
        }

        Name = name.Trim();
        Description = description?.Trim();

        return Result.Updated;
    }

    public void Activate() => IsActive = true;

    public Result<Updated> Deactivate()
    {
        if (_products.Any(p => p.IsActive))
        {
            return ProductCategoryErrors.HasActiveProducts;
        }

        IsActive = false;
        return Result.Updated;
    }
}