using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Products.Brands;

public static class BrandErrors
{
    public static Error NameRequired =>
        Error.Validation("Brand_Name_Required", "Brand name is required.");

    public static Error DuplicateName =>
        Error.Conflict("Brand_Duplicate_Name", "A brand with this name already exists.");

    public static Error HasActiveProducts =>
        Error.Conflict("Brand_Has_Active_Products", "Cannot deactivate a brand that still has active products.");

    public static Error NotFound =>
        Error.NotFound("Brand_Not_Found", "Brand was not found.");
}