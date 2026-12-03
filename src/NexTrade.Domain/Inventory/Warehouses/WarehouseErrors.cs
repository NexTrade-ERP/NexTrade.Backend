using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Inventory.Warehouses;

public static class WarehouseErrors
{
    public static Error CodeRequired =>
        Error.Validation("Warehouse_Code_Required", "Warehouse code is required.");

    public static Error NameRequired =>
        Error.Validation("Warehouse_Name_Required", "Warehouse name is required.");

    public static Error DuplicateCode =>
        Error.Conflict("Warehouse_Duplicate_Code", "A warehouse with this code already exists.");

    public static Error CannotDeactivateWithStock =>
        Error.Conflict("Warehouse_Has_Stock", "Cannot deactivate a warehouse that still holds inventory.");

    public static Error NotFound =>
        Error.NotFound("Warehouse_Not_Found", "Warehouse was not found.");
}