using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;
using NexTrade.Domain.Inventory.Balances;
using NexTrade.Domain.Inventory.Movements;
using NexTrade.Domain.Products.Brands;
using NexTrade.Domain.Products.Categories;
using NexTrade.Domain.Products.SerialNumbers;

namespace NexTrade.Domain.Products.Catalog;

public sealed class Product : AuditableEntity
{
    public Guid CategoryId { get; private set; }
    public Guid BrandId { get; private set; }
    public string? SKU { get; private set; }
    public string? Name { get; private set; }
    public string? Description { get; private set; }
    public string? BaseUnit { get; private set; }
    public decimal ReorderLevel { get; private set; }
    public bool TrackSerialNumbers { get; private set; }
    public bool IsActive { get; private set; }

    public bool HasVariants => _variants.Count > 0;

    public ProductCategory? Category { get; set; }
    public Brand? Brand { get; set; }

    private readonly List<ProductVariant> _variants = [];
    public IEnumerable<ProductVariant> Variants => _variants.AsReadOnly();

    private readonly List<ProductSerialNumber> _serialNumbers = [];
    public IEnumerable<ProductSerialNumber> SerialNumbers => _serialNumbers.AsReadOnly();

    private readonly List<StockBalance> _stockBalances = [];
    public IEnumerable<StockBalance> StockBalances => _stockBalances.AsReadOnly();

    private readonly List<StockMovement> _stockMovements = [];
    public IEnumerable<StockMovement> StockMovements => _stockMovements.AsReadOnly();

    private Product() { }

    private Product(
        Guid id,
        Guid categoryId,
        Guid brandId,
        string sku,
        string name,
        string? description,
        string baseUnit,
        decimal reorderLevel,
        bool trackSerialNumbers,
        bool isActive)
        : base(id)
    {
        CategoryId = categoryId;
        BrandId = brandId;
        SKU = sku;
        Name = name;
        Description = description;
        BaseUnit = baseUnit;
        ReorderLevel = reorderLevel;
        TrackSerialNumbers = trackSerialNumbers;
        IsActive = isActive;
    }

    public static Result<Product> Create(
        Guid id,
        Guid categoryId,
        Guid brandId,
        string sku,
        string name,
        string baseUnit,
        decimal reorderLevel = 0m,
        bool trackSerialNumbers = false,
        string? description = null)
    {
        if (categoryId == Guid.Empty)
        {
            return ProductErrors.CategoryRequired;
        }

        if (brandId == Guid.Empty)
        {
            return ProductErrors.BrandRequired;
        }

        if (string.IsNullOrWhiteSpace(sku))
        {
            return ProductErrors.SkuRequired;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return ProductErrors.NameRequired;
        }

        if (string.IsNullOrWhiteSpace(baseUnit))
        {
            return ProductErrors.BaseUnitRequired;
        }

        if (reorderLevel < 0)
        {
            return ProductErrors.ReorderLevelInvalid;
        }

        return new Product(
            id,
            categoryId,
            brandId,
            sku.Trim().ToUpperInvariant(),
            name.Trim(),
            description?.Trim(),
            baseUnit.Trim(),
            reorderLevel,
            trackSerialNumbers,
            isActive: true);
    }

    public Result<Updated> UpdateDetails(
        Guid categoryId,
        Guid brandId,
        string sku,
        string name,
        string baseUnit,
        decimal reorderLevel,
        string? description)
    {
        if (categoryId == Guid.Empty)
        {
            return ProductErrors.CategoryRequired;
        }

        if (brandId == Guid.Empty)
        {
            return ProductErrors.BrandRequired;
        }

        if (string.IsNullOrWhiteSpace(sku))
        {
            return ProductErrors.SkuRequired;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return ProductErrors.NameRequired;
        }

        if (string.IsNullOrWhiteSpace(baseUnit))
        {
            return ProductErrors.BaseUnitRequired;
        }

        if (reorderLevel < 0)
        {
            return ProductErrors.ReorderLevelInvalid;
        }

        CategoryId = categoryId;
        BrandId = brandId;
        SKU = sku.Trim().ToUpperInvariant();
        Name = name.Trim();
        BaseUnit = baseUnit.Trim();
        ReorderLevel = reorderLevel;
        Description = description?.Trim();

        return Result.Updated;
    }

    public Result<ProductVariant> AddVariant(
        Guid variantId,
        string variantSku,
        string? model = null,
        string? color = null,
        string? capacity = null)
    {
        if (!IsActive)
        {
            return ProductErrors.InactiveProduct;
        }

        string normalizedSku = variantSku.Trim().ToUpperInvariant();
        if (_variants.Any(v => v.VariantSKU == normalizedSku))
        {
            return ProductVariantErrors.DuplicateSku;
        }

        var variantResult = ProductVariant.Create(variantId, Id, normalizedSku, model, color, capacity);
        if (variantResult.IsError)
        {
            return variantResult.Errors;
        }

        _variants.Add(variantResult.Value);
        return variantResult.Value;
    }

    public Result<Updated> SetSerialTracking(bool trackSerialNumbers, bool hasExistingStockMovements)
    {
        if (hasExistingStockMovements && TrackSerialNumbers != trackSerialNumbers)
        {
            return ProductErrors.CannotChangeSerialTrackingWithMovements;
        }

        TrackSerialNumbers = trackSerialNumbers;
        return Result.Updated;
    }

    public void Activate() => IsActive = true;

    public Result<Updated> Deactivate()
    {
        if (_stockBalances.Any(sb => sb.QuantityOnHand > 0))
        {
            return ProductErrors.CannotDeactivateWithStock;
        }

        IsActive = false;
        foreach (var variant in _variants.Where(v => v.IsActive))
        {
            variant.Deactivate();
        }

        return Result.Updated;
    }
}