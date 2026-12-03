using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.GoodsReceipts;

public static class GoodsReceiptItemErrors
{
    public static Error PurchaseOrderItemRequired =>
        Error.Validation(
            "GoodsReceiptItem_PurchaseOrderItem_Required",
            "A purchase order item is required.");

    public static Error WarehouseRequired =>
        Error.Validation(
            "GoodsReceiptItem_Warehouse_Required",
            "A warehouse is required.");

    public static Error InvalidQuantity =>
        Error.Validation(
            "GoodsReceiptItem_Invalid_Quantity",
            "Received quantity must be greater than zero.");

    public static Error InvalidInspectionQuantities =>
        Error.Validation(
            "GoodsReceiptItem_Invalid_Inspection_Quantities",
            "Accepted and rejected quantities must be non-negative and their sum must equal received quantity.");

    public static Error InspectionAlreadyCompleted =>
        Error.Conflict(
            "GoodsReceiptItem_Inspection_Completed",
            "Inspection has already been completed.");

    public static Error InspectionNotCompleted =>
        Error.Conflict(
            "GoodsReceiptItem_Inspection_Not_Completed",
            "The item inspection has not been completed.");

    public static Error InvalidInspectionStatus =>
        Error.Validation(
            "GoodsReceiptItem_Invalid_Inspection_Status",
            "Inspection status is invalid.");
}