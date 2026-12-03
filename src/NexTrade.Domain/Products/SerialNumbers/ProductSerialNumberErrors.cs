using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Products.SerialNumbers;

public static class ProductSerialNumberErrors
{
    public static Error ProductRequired =>
        Error.Validation("ProductSerialNumber_Product_Required", "Product is required.");

    public static Error WarehouseRequired =>
        Error.Validation("ProductSerialNumber_Warehouse_Required", "Warehouse is required.");

    public static Error SerialNumberRequired =>
        Error.Validation("ProductSerialNumber_SerialNumber_Required", "Serial number is required.");

    public static Error DuplicateSerialNumber =>
        Error.Conflict("ProductSerialNumber_Duplicate", "Serial number already exists.");

    public static Error NotAvailableForSale =>
        Error.Conflict("ProductSerialNumber_Not_Available", "Serial number is not currently in stock for sale.");

    public static Error CannotTransfer =>
        Error.Conflict("ProductSerialNumber_Cannot_Transfer", "Only in-stock serial numbers can be transferred.");

    public static Error NotInTransit =>
        Error.Conflict("ProductSerialNumber_Not_In_Transit", "Serial number is not currently in transit.");

    public static Error NotSold =>
        Error.Conflict("ProductSerialNumber_Not_Sold", "Only sold serial numbers can be processed as a sales return.");

    public static Error CannotReturnToSupplier =>
        Error.Conflict("ProductSerialNumber_Cannot_Return_Supplier", "Serial number must be in stock or quarantine to return to supplier.");

    public static Error CannotScrap =>
        Error.Conflict("ProductSerialNumber_Cannot_Scrap", "Cannot scrap a serial number that is already sold or returned to supplier.");

    public static Error NotFound =>
        Error.NotFound("ProductSerialNumber_Not_Found", "Serial number was not found.");
}