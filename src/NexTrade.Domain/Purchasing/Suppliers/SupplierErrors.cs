using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.Suppliers;

public static class SupplierErrors
{
    public static Error CodeRequired =>
        Error.Validation(
            "Supplier_Code_Required",
            "Supplier code is required.");

    public static Error NameRequired =>
        Error.Validation(
            "Supplier_Name_Required",
            "Supplier name is required.");

    public static Error CountryRequired =>
        Error.Validation(
            "Supplier_Country_Required",
            "Supplier country is required.");

    public static Error InvalidSupplierType =>
        Error.Validation(
            "Supplier_Invalid_Type",
            "Supplier type is invalid.");

    public static Error DuplicateCode =>
        Error.Conflict(
            "Supplier_Duplicate_Code",
            "A supplier with this code already exists.");

    public static Error NotFound =>
        Error.NotFound(
            "Supplier_Not_Found",
            "Supplier was not found.");

    public static Error InactiveSupplier =>
        Error.Conflict(
            "Supplier_Inactive",
            "Cannot perform this operation with an inactive supplier.");
}