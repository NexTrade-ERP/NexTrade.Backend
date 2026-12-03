using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.PurchaseInvoices;

public static class PurchaseInvoiceErrors
{
    public static Error SupplierRequired =>
        Error.Validation(
            "PurchaseInvoice_Supplier_Required",
            "A supplier is required.");

    public static Error PurchaseOrderRequired =>
        Error.Validation(
            "PurchaseInvoice_PurchaseOrder_Required",
            "A purchase order is required.");

    public static Error InvoiceNumberRequired =>
        Error.Validation(
            "PurchaseInvoice_Number_Required",
            "Invoice number is required.");

    public static Error InvalidInvoiceDate =>
        Error.Validation(
            "PurchaseInvoice_Invalid_Date",
            "Invoice date is invalid.");

    public static Error InvalidCurrency =>
        Error.Validation(
            "PurchaseInvoice_Invalid_Currency",
            "Currency code is required.");

    public static Error InvalidExchangeRate =>
        Error.Validation(
            "PurchaseInvoice_Invalid_Exchange_Rate",
            "Exchange rate must be greater than zero.");

    public static Error EmptyItems =>
        Error.Validation(
            "PurchaseInvoice_Empty_Items",
            "Purchase invoice must contain at least one item.");

    public static Error DuplicateItem =>
        Error.Conflict(
            "PurchaseInvoice_Duplicate_Item",
            "This purchase order item already exists in the invoice.");

    public static Error CannotModify =>
        Error.Conflict(
            "PurchaseInvoice_Cannot_Modify",
            "This invoice cannot be modified in its current status.");

    public static Error CannotPost =>
        Error.Conflict(
            "PurchaseInvoice_Cannot_Post",
            "This invoice cannot be posted.");

    public static Error InvalidTransition =>
        Error.Conflict(
            "PurchaseInvoice_Invalid_Transition",
            "This status transition is not allowed.");

    public static Error InvalidPostingData =>
        Error.Validation(
            "PurchaseInvoice_Invalid_Posting_Data",
            "Valid user and timestamp are required for posting.");

    public static Error NotFound =>
        Error.NotFound(
            "PurchaseInvoice_Not_Found",
            "Purchase invoice was not found.");
}