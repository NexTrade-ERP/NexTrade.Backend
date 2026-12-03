using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.PurchaseOrders;

public static class PurchaseOrderItemErrors
{
    public static Error ProductRequired =>
        Error.Validation(
            "PurchaseOrderItem_Product_Required",
            "Product and product variant are required.");

    public static Error InvalidQuantity =>
        Error.Validation(
            "PurchaseOrderItem_Invalid_Quantity",
            "Ordered quantity must be greater than zero.");

    public static Error InvalidUnitCost =>
        Error.Validation(
            "PurchaseOrderItem_Invalid_Unit_Cost",
            "Unit cost must be greater than zero.");

    public static Error InvalidDiscount =>
        Error.Validation(
            "PurchaseOrderItem_Invalid_Discount",
            "Discount amount is invalid.");

    public static Error InvalidTax =>
        Error.Validation(
            "PurchaseOrderItem_Invalid_Tax",
            "Tax amount cannot be negative.");

    public static Error NotFound =>
        Error.NotFound(
            "PurchaseOrderItem_Not_Found",
            "Purchase order item was not found.");

    public static Error InvalidReceivedQuantity =>
    Error.Validation(
        "PurchaseOrder_Invalid_Received_Quantity",
        "Received quantity cannot be negative.");

    public static Error ReceivedQuantityExceedsOrdered =>
        Error.Conflict(
            "PurchaseOrder_Received_Quantity_Exceeds_Ordered",
            "Received quantity cannot exceed ordered quantity.");
}