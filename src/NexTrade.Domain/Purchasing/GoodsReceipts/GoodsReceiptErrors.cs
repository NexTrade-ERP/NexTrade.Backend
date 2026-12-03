using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.GoodsReceipts;

public static class GoodsReceiptErrors
{
    public static Error PurchaseOrderRequired =>
        Error.Validation(
            "GoodsReceipt_PurchaseOrder_Required",
            "A purchase order is required.");

    public static Error ReceiptNumberRequired =>
        Error.Validation(
            "GoodsReceipt_Number_Required",
            "Goods receipt number is required.");

    public static Error InvalidReceiptDate =>
        Error.Validation(
            "GoodsReceipt_Invalid_Date",
            "Goods receipt date is invalid.");

    public static Error EmptyItems =>
        Error.Validation(
            "GoodsReceipt_Empty_Items",
            "Goods receipt must contain at least one item.");

    public static Error InvalidStatus =>
        Error.Validation(
            "GoodsReceipt_Invalid_Status",
            "Goods receipt status is invalid.");

    public static Error CannotModify =>
        Error.Conflict(
            "GoodsReceipt_Cannot_Modify",
            "This goods receipt cannot be modified in its current status.");

    public static Error CannotPost =>
        Error.Conflict(
            "GoodsReceipt_Cannot_Post",
            "This goods receipt cannot be posted.");

    public static Error InvalidTransition =>
        Error.Conflict(
            "GoodsReceipt_Invalid_Transition",
            "This status transition is not allowed.");

    public static Error DuplicateItem =>
        Error.Conflict(
            "GoodsReceipt_Duplicate_Item",
            "This purchase order item already exists for this warehouse.");

    public static Error ItemNotFound =>
        Error.NotFound(
            "GoodsReceipt_Item_Not_Found",
            "Goods receipt item was not found.");

    public static Error InvalidPostingData =>
        Error.Validation(
            "GoodsReceipt_Invalid_Posting_Data",
            "Valid user and timestamp are required for posting.");

    public static Error NotFound =>
        Error.NotFound(
            "GoodsReceipt_Not_Found",
            "Goods receipt was not found.");
}