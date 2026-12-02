using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Products.Catalog;

public static class ProductErrors
{
    public static Error CategoryRequired =>
        Error.Validation("Product_Category_Required", "Product category is required.");

    public static Error BrandRequired =>
        Error.Validation("Product_Brand_Required", "Product brand is required.");

    public static Error SkuRequired =>
        Error.Validation("Product_SKU_Required", "Product SKU is required.");

    public static Error NameRequired =>
        Error.Validation("Product_Name_Required", "Product name is required.");

    public static Error BaseUnitRequired =>
        Error.Validation("Product_BaseUnit_Required", "Base unit is required.");

    public static Error ReorderLevelInvalid =>
        Error.Validation("Product_ReorderLevel_Invalid", "Reorder level must be zero or greater.");

    public static Error DuplicateSku =>
        Error.Conflict("Product_Duplicate_SKU", "A product with this SKU already exists.");

    public static Error InactiveProduct =>
        Error.Conflict("Product_Inactive", "Cannot perform this operation on an inactive product.");

    public static Error CannotDeactivateWithStock =>
        Error.Conflict("Product_Has_Stock", "Cannot deactivate a product that still has stock on hand.");

    public static Error CannotChangeSerialTrackingWithMovements =>
        Error.Conflict("Product_SerialTracking_Locked", "Cannot change serial number tracking after stock movements have been recorded.");

    public static Error NotFound =>
        Error.NotFound("Product_Not_Found", "Product was not found.");
}