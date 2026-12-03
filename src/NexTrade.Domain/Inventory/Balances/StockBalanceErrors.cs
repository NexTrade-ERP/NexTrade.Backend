using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Inventory.Balances;

public static class StockBalanceErrors
{
    public static Error WarehouseRequired =>
        Error.Validation("StockBalance_Warehouse_Required", "Warehouse is required.");

    public static Error ProductRequired =>
        Error.Validation("StockBalance_Product_Required", "Product is required.");

    public static Error MovementQuantityInvalid =>
        Error.Validation("StockBalance_MovementQuantity_Invalid", "Stock movement quantity must be greater than zero.");

    public static Error UnitCostInvalid =>
        Error.Validation("StockBalance_UnitCost_Invalid", "Unit cost cannot be negative.");

    public static Error ReorderLevelInvalid =>
        Error.Validation("StockBalance_ReorderLevel_Invalid", "Reorder level cannot be negative.");

    public static Error InsufficientStock =>
        Error.Conflict("StockBalance_Insufficient_Stock", "Insufficient available stock in the warehouse.");

    public static Error NotFound =>
        Error.NotFound("StockBalance_Not_Found", "Stock balance was not found.");
}