using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;
using NexTrade.Domain.Products.Catalog;

namespace NexTrade.Domain.Products.Brands;

public sealed class Brand : AuditableEntity
{
    public string? Name { get; private set; }
    public string? Country { get; private set; }
    public bool IsActive { get; private set; }

    private readonly List<Product> _products = [];
    public IEnumerable<Product> Products => _products.AsReadOnly();

    private Brand() { }

    private Brand(Guid id, string name, string? country, bool isActive)
        : base(id)
    {
        Name = name;
        Country = country;
        IsActive = isActive;
    }

    public static Result<Brand> Create(Guid id, string name, string? country = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return BrandErrors.NameRequired;
        }

        return new Brand(id, name.Trim(), country?.Trim(), isActive: true);
    }

    public Result<Updated> Update(string name, string? country)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return BrandErrors.NameRequired;
        }

        Name = name.Trim();
        Country = country?.Trim();

        return Result.Updated;
    }

    public void Activate() => IsActive = true;

    public Result<Updated> Deactivate()
    {
        if (_products.Any(p => p.IsActive))
        {
            return BrandErrors.HasActiveProducts;
        }

        IsActive = false;
        return Result.Updated;
    }
}