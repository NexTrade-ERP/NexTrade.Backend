using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.PurchaseInvoices;

public static class PurchaseInvoiceItemErrors
{
    public static Error PurchaseOrderItemRequired =>
        Error.Validation(
            "PurchaseInvoiceItem_PurchaseOrderItem_Required",
            "A purchase order item is required.");

    public static Error AllocationNotFound =>
        Error.NotFound(
            "PurchaseInvoiceItem_Allocation_Not_Found",
            "Receipt allocation was not found.");
    public static Error InvalidQuantity =>
        Error.Validation(
            "PurchaseInvoiceItem_Invalid_Quantity",
            "Invoice quantity must be greater than zero.");

    public static Error InvalidUnitCost =>
        Error.Validation(
            "PurchaseInvoiceItem_Invalid_Unit_Cost",
            "Unit cost must be greater than zero.");

    public static Error InvalidTax =>
        Error.Validation(
            "PurchaseInvoiceItem_Invalid_Tax",
            "Tax amount cannot be negative.");

    public static Error EmptyAllocations =>
        Error.Validation(
            "PurchaseInvoiceItem_Empty_Allocations",
            "Invoice item must have at least one receipt allocation.");

    public static Error AllocationQuantityMismatch =>
        Error.Validation(
            "PurchaseInvoiceItem_Allocation_Quantity_Mismatch",
            "Total allocated quantity must equal invoice quantity.");

    public static Error DuplicateAllocation =>
        Error.Conflict(
            "PurchaseInvoiceItem_Duplicate_Allocation",
            "This goods receipt item is already allocated.");

    public static Error NotFound =>
        Error.NotFound(
            "PurchaseInvoiceItem_Not_Found",
            "Purchase invoice item was not found.");
}