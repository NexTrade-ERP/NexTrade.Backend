using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.PurchaseOrders;

public static class PurchaseOrderErrors
{
    public static Error SupplierRequired =>
        Error.Validation(
            "PurchaseOrder_Supplier_Required",
            "A supplier is required.");

    public static Error OrderNumberRequired =>
        Error.Validation(
            "PurchaseOrder_Order_Number_Required",
            "Purchase order number is required.");

    public static Error InvalidOrderDate =>
        Error.Validation(
            "PurchaseOrder_Invalid_Date",
            "Purchase order date is invalid.");

    public static Error InvalidCurrency =>
        Error.Validation(
            "PurchaseOrder_Invalid_Currency",
            "Currency code is required.");

    public static Error InvalidExchangeRate =>
        Error.Validation(
            "PurchaseOrder_Invalid_Exchange_Rate",
            "Exchange rate must be greater than zero.");

    public static Error EmptyItems =>
        Error.Validation(
            "PurchaseOrder_Empty_Items",
            "Purchase order must contain at least one item.");

    public static Error DuplicateVariant =>
        Error.Conflict(
            "PurchaseOrder_Duplicate_Variant",
            "This product variant already exists in the purchase order.");

    public static Error InvalidApprovalData =>
        Error.Validation(
            "PurchaseOrder_Invalid_Approval_Data",
            "Valid user and timestamp are required for this operation.");

    public static Error InvalidTransition =>
        Error.Conflict(
            "PurchaseOrder_Invalid_Status_Transition",
            "This status transition is not allowed.");

    public static Error CannotModify =>
        Error.Conflict(
            "PurchaseOrder_Cannot_Modify",
            "This purchase order cannot be modified in its current status.");

    public static Error CannotApprove =>
        Error.Conflict(
            "PurchaseOrder_Cannot_Approve",
            "Only pending purchase orders can be approved.");

    public static Error CannotReject =>
        Error.Conflict(
            "PurchaseOrder_Cannot_Reject",
            "Only pending purchase orders can be rejected.");

    public static Error RejectionReasonRequired =>
        Error.Validation(
            "PurchaseOrder_Rejection_Reason_Required",
            "A rejection reason is required.");

    public static Error NotFound =>
        Error.NotFound(
            "PurchaseOrder_Not_Found",
            "Purchase order was not found.");

    public static Error CannotReceive =>
    Error.Conflict(
        "PurchaseOrder_Cannot_Receive",
        "Only approved or partially received purchase orders can receive goods.");

    public static Error PurchaseOrderItemNotFound =>
        Error.NotFound(
            "PurchaseOrder_Item_Not_Found",
            "Purchase order item was not found.");

    public static Error InvalidReceivedQuantities =>
        Error.Validation(
            "PurchaseOrder_Invalid_Received_Quantities",
            "Received quantities are invalid.");
}