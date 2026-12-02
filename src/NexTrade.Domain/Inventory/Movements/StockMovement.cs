using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;
using NexTrade.Domain.Inventory.Movements.Enums;
using NexTrade.Domain.Inventory.Warehouses;
using NexTrade.Domain.Products.Catalog;

namespace NexTrade.Domain.Inventory.Movements;

public sealed class StockMovement : AuditableEntity
{
    public Guid WarehouseId { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid? ProductVariantId { get; private set; }
    public StockMovementType MovementType { get; private set; }
    public decimal QuantityIn { get; private set; }
    public decimal QuantityOut { get; private set; }
    public decimal UnitCost { get; private set; }
    public string? SourceType { get; private set; }
    public Guid SourceId { get; private set; }
    public DateTimeOffset MovementDate { get; private set; }
    public Guid CreatedByEmployeeId { get; private set; }

    public decimal TotalCost => (QuantityIn > 0 ? QuantityIn : QuantityOut) * UnitCost;

    public Warehouse? Warehouse { get; set; }
    public Product? Product { get; set; }
    public ProductVariant? ProductVariant { get; set; }

    private StockMovement() { }

    private StockMovement(
        Guid id,
        Guid warehouseId,
        Guid productId,
        Guid? productVariantId,
        StockMovementType movementType,
        decimal quantityIn,
        decimal quantityOut,
        decimal unitCost,
        string sourceType,
        Guid sourceId,
        DateTimeOffset movementDate,
        Guid createdByEmployeeId)
        : base(id)
    {
        WarehouseId = warehouseId;
        ProductId = productId;
        ProductVariantId = productVariantId;
        MovementType = movementType;
        QuantityIn = quantityIn;
        QuantityOut = quantityOut;
        UnitCost = unitCost;
        SourceType = sourceType;
        SourceId = sourceId;
        MovementDate = movementDate;
        CreatedByEmployeeId = createdByEmployeeId;
    }

    public static Result<StockMovement> RecordInbound(
        Guid id,
        Guid warehouseId,
        Guid productId,
        StockMovementType movementType,
        decimal quantityIn,
        decimal unitCost,
        string sourceType,
        Guid sourceId,
        Guid createdByEmployeeId,
        Guid? productVariantId = null,
        DateTimeOffset? movementDate = null)
    {
        if (!IsInboundType(movementType))
        {
            return StockMovementErrors.InvalidMovementDirection;
        }

        if (quantityIn <= 0)
        {
            return StockMovementErrors.QuantityRequired;
        }

        var commonValidation = ValidateCommon(warehouseId, productId, unitCost, sourceType, sourceId, createdByEmployeeId);
        if (commonValidation.IsError)
        {
            return commonValidation.Errors;
        }

        return new StockMovement(
            id,
            warehouseId,
            productId,
            productVariantId,
            movementType,
            quantityIn,
            quantityOut: 0m,
            unitCost,
            sourceType.Trim(),
            sourceId,
            movementDate ?? DateTimeOffset.UtcNow,
            createdByEmployeeId);
    }

    public static Result<StockMovement> RecordOutbound(
        Guid id,
        Guid warehouseId,
        Guid productId,
        StockMovementType movementType,
        decimal quantityOut,
        decimal unitCost,
        string sourceType,
        Guid sourceId,
        Guid createdByEmployeeId,
        Guid? productVariantId = null,
        DateTimeOffset? movementDate = null)
    {
        if (IsInboundType(movementType))
        {
            return StockMovementErrors.InvalidMovementDirection;
        }

        if (quantityOut <= 0)
        {
            return StockMovementErrors.QuantityRequired;
        }

        var commonValidation = ValidateCommon(warehouseId, productId, unitCost, sourceType, sourceId, createdByEmployeeId);
        if (commonValidation.IsError)
        {
            return commonValidation.Errors;
        }

        return new StockMovement(
            id,
            warehouseId,
            productId,
            productVariantId,
            movementType,
            quantityIn: 0m,
            quantityOut,
            unitCost,
            sourceType.Trim(),
            sourceId,
            movementDate ?? DateTimeOffset.UtcNow,
            createdByEmployeeId);
    }

    private static bool IsInboundType(StockMovementType type) =>
        type is StockMovementType.GoodsReceipt
            or StockMovementType.SalesReturn
            or StockMovementType.TransferIn
            or StockMovementType.AdjustmentIncrease;

    private static Result<Success> ValidateCommon(
        Guid warehouseId,
        Guid productId,
        decimal unitCost,
        string sourceType,
        Guid sourceId,
        Guid createdByEmployeeId)
    {
        if (warehouseId == Guid.Empty)
        {
            return StockMovementErrors.WarehouseRequired;
        }

        if (productId == Guid.Empty)
        {
            return StockMovementErrors.ProductRequired;
        }

        if (unitCost < 0)
        {
            return StockMovementErrors.UnitCostInvalid;
        }

        if (string.IsNullOrWhiteSpace(sourceType))
        {
            return StockMovementErrors.SourceTypeRequired;
        }

        if (sourceId == Guid.Empty)
        {
            return StockMovementErrors.SourceIdRequired;
        }

        if (createdByEmployeeId == Guid.Empty)
        {
            return StockMovementErrors.CreatedByEmployeeRequired;
        }

        return Result.Success;
    }
}