using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;
using NexTrade.Domain.Inventory.Balances;
using NexTrade.Domain.Inventory.Movements;
using NexTrade.Domain.Products.SerialNumbers;

namespace NexTrade.Domain.Products.Catalog;

public sealed class ProductVariant : AuditableEntity
{
    public Guid ProductId { get; private set; }
    public string? VariantSKU { get; private set; }
    public string? Model { get; private set; }
    public string? Color { get; private set; }
    public string? Capacity { get; private set; }
    public bool IsActive { get; private set; }

    public string DisplaySpecs => string.Join(" | ", new[] { Model, Color, Capacity }.Where(x => !string.IsNullOrWhiteSpace(x)));

    public Product? Product { get; set; }

    private readonly List<ProductSerialNumber> _serialNumbers = [];
    public IEnumerable<ProductSerialNumber> SerialNumbers => _serialNumbers.AsReadOnly();

    private readonly List<StockBalance> _stockBalances = [];
    public IEnumerable<StockBalance> StockBalances => _stockBalances.AsReadOnly();

    private readonly List<StockMovement> _stockMovements = [];
    public IEnumerable<StockMovement> StockMovements => _stockMovements.AsReadOnly();

    private ProductVariant() { }

    private ProductVariant(
        Guid id,
        Guid productId,
        string variantSku,
        string? model,
        string? color,
        string? capacity,
        bool isActive)
        : base(id)
    {
        ProductId = productId;
        VariantSKU = variantSku;
        Model = model;
        Color = color;
        Capacity = capacity;
        IsActive = isActive;
    }

    public static Result<ProductVariant> Create(
        Guid id,
        Guid productId,
        string variantSku,
        string? model = null,
        string? color = null,
        string? capacity = null)
    {
        if (productId == Guid.Empty)
        {
            return ProductVariantErrors.ProductRequired;
        }

        if (string.IsNullOrWhiteSpace(variantSku))
        {
            return ProductVariantErrors.SkuRequired;
        }

        return new ProductVariant(
            id,
            productId,
            variantSku.Trim().ToUpperInvariant(),
            model?.Trim(),
            color?.Trim(),
            capacity?.Trim(),
            isActive: true);
    }

    public Result<Updated> Update(string variantSku, string? model, string? color, string? capacity)
    {
        if (string.IsNullOrWhiteSpace(variantSku))
        {
            return ProductVariantErrors.SkuRequired;
        }

        VariantSKU = variantSku.Trim().ToUpperInvariant();
        Model = model?.Trim();
        Color = color?.Trim();
        Capacity = capacity?.Trim();

        return Result.Updated;
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}