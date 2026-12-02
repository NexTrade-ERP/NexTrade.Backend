using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Inventory.Movements;

public static class StockMovementErrors
{
    public static Error WarehouseRequired =>
        Error.Validation("StockMovement_Warehouse_Required", "Warehouse is required.");

    public static Error ProductRequired =>
        Error.Validation("StockMovement_Product_Required", "Product is required.");

    public static Error QuantityRequired =>
        Error.Validation("StockMovement_Quantity_Required", "Movement quantity must be greater than zero.");

    public static Error InvalidMovementDirection =>
        Error.Validation("StockMovement_Invalid_Direction", "Movement type does not match inbound/outbound direction.");

    public static Error UnitCostInvalid =>
        Error.Validation("StockMovement_UnitCost_Invalid", "Unit cost cannot be negative.");

    public static Error SourceTypeRequired =>
        Error.Validation("StockMovement_SourceType_Required", "Source type is required.");

    public static Error SourceIdRequired =>
        Error.Validation("StockMovement_SourceId_Required", "Source ID is required.");

    public static Error CreatedByEmployeeRequired =>
        Error.Validation("StockMovement_CreatedByEmployee_Required", "Created by employee ID is required.");

    public static Error NotFound =>
        Error.NotFound("StockMovement_Not_Found", "Stock movement was not found.");
}