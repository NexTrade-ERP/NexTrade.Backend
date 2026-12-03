using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;
using NexTrade.Domain.Inventory.Balances.Events;
using NexTrade.Domain.Inventory.Warehouses;
using NexTrade.Domain.Products.Catalog;

namespace NexTrade.Domain.Inventory.Balances;

public sealed class StockBalance : AuditableEntity
{
    public Guid WarehouseId { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid? ProductVariantId { get; private set; }
    public decimal QuantityOnHand { get; private set; }
    public decimal AverageUnitCost { get; private set; }
    public decimal ReorderLevel { get; private set; }
    public DateTimeOffset LastUpdatedAt { get; private set; }

    public decimal TotalInventoryValue => QuantityOnHand * AverageUnitCost;
    public bool IsBelowReorderLevel => QuantityOnHand <= ReorderLevel;

    public Warehouse? Warehouse { get; set; }
    public Product? Product { get; set; }
    public ProductVariant? ProductVariant { get; set; }

    private StockBalance() { }

    private StockBalance(
        Guid id,
        Guid warehouseId,
        Guid productId,
        Guid? productVariantId,
        decimal quantityOnHand,
        decimal averageUnitCost,
        decimal reorderLevel,
        DateTimeOffset lastUpdatedAt)
        : base(id)
    {
        WarehouseId = warehouseId;
        ProductId = productId;
        ProductVariantId = productVariantId;
        QuantityOnHand = quantityOnHand;
        AverageUnitCost = averageUnitCost;
        ReorderLevel = reorderLevel;
        LastUpdatedAt = lastUpdatedAt;
    }

    public static Result<StockBalance> Create(
        Guid id,
        Guid warehouseId,
        Guid productId,
        Guid? productVariantId = null,
        decimal reorderLevel = 0m)
    {
        if (warehouseId == Guid.Empty)
        {
            return StockBalanceErrors.WarehouseRequired;
        }

        if (productId == Guid.Empty)
        {
            return StockBalanceErrors.ProductRequired;
        }

        if (reorderLevel < 0)
        {
            return StockBalanceErrors.ReorderLevelInvalid;
        }

        return new StockBalance(
            id,
            warehouseId,
            productId,
            productVariantId,
            quantityOnHand: 0m,
            averageUnitCost: 0m,
            reorderLevel,
            DateTimeOffset.UtcNow);
    }

    public Result<Updated> ReceiveStock(decimal quantityIn, decimal incomingUnitCost)
    {
        if (quantityIn <= 0)
        {
            return StockBalanceErrors.MovementQuantityInvalid;
        }

        if (incomingUnitCost < 0)
        {
            return StockBalanceErrors.UnitCostInvalid;
        }

        decimal newQuantity = QuantityOnHand + quantityIn;
        decimal existingTotalCost = Math.Max(QuantityOnHand, 0m) * AverageUnitCost;
        decimal incomingTotalCost = quantityIn * incomingUnitCost;

        AverageUnitCost = newQuantity > 0
            ? (existingTotalCost + incomingTotalCost) / newQuantity
            : 0m;

        QuantityOnHand = newQuantity;
        LastUpdatedAt = DateTimeOffset.UtcNow;

        return Result.Updated;
    }

    public Result<Updated> IssueStock(decimal quantityOut, bool allowNegativeStock = false)
    {
        if (quantityOut <= 0)
        {
            return StockBalanceErrors.MovementQuantityInvalid;
        }

        if (!allowNegativeStock && QuantityOnHand < quantityOut)
        {
            return StockBalanceErrors.InsufficientStock;
        }

        QuantityOnHand -= quantityOut;
        LastUpdatedAt = DateTimeOffset.UtcNow;

        if (QuantityOnHand <= ReorderLevel)
        {
            AddDomainEvent(new LowStockThresholdReachedEvent { StockBalanceId = Id });
        }

        return Result.Updated;
    }

    public Result<Updated> SetReorderLevel(decimal reorderLevel)
    {
        if (reorderLevel < 0)
        {
            return StockBalanceErrors.ReorderLevelInvalid;
        }

        ReorderLevel = reorderLevel;
        LastUpdatedAt = DateTimeOffset.UtcNow;

        return Result.Updated;
    }
}