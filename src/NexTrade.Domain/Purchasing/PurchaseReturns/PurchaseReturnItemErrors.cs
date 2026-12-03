using NexTrade.Domain.Common.Results;
using static NexTrade.Domain.Common.Results.Error;

namespace NexTrade.Domain.Purchasing.PurchaseReturns;

public static class PurchaseReturnItemErrors
{
    public static readonly Error GoodsReceiptItemRequired =
        Error.Validation(
            "PurchaseReturnItem.GoodsReceiptItemRequired",
            "Goods receipt item is required.");
    
    public static readonly Error InvalidId =
        Error.Validation(
            "PurchaseReturnItem.InvalidId",
            "Purchase return item ID is required.");

    public static readonly Error InvalidQuantity =
        Error.Validation(
            "PurchaseReturnItem.InvalidQuantity",
            "Return quantity must be greater than zero.");

    public static readonly Error InvalidUnitCost =
        Error.Validation(
            "PurchaseReturnItem.InvalidUnitCost",
            "Unit cost must be greater than zero.");

    public static readonly Error InvalidReturnReason =
        Error.Validation(
            "PurchaseReturnItem.InvalidReturnReason",
            "Item return reason is required.");
}