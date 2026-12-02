using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Products.Catalog;

public static class ProductVariantErrors
{
    public static Error ProductRequired =>
        Error.Validation("ProductVariant_Product_Required", "Product is required.");

    public static Error SkuRequired =>
        Error.Validation("ProductVariant_SKU_Required", "Variant SKU is required.");

    public static Error DuplicateSku =>
        Error.Conflict("ProductVariant_Duplicate_SKU", "A variant with this SKU already exists.");

    public static Error NotFound =>
        Error.NotFound("ProductVariant_Not_Found", "Product variant was not found.");
}