using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.PurchaseInvoices;

public static class PurchaseInvoiceItemReceiptAllocationErrors
{
    public static Error GoodsReceiptItemRequired =>
        Error.Validation(
            "PurchaseInvoiceAllocation_GoodsReceiptItem_Required",
            "A goods receipt item is required.");

    public static Error InvalidQuantity =>
        Error.Validation(
            "PurchaseInvoiceAllocation_Invalid_Quantity",
            "Allocated quantity must be greater than zero.");
}