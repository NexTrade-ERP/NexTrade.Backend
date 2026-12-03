using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.PurchaseReturns;

public static class PurchaseReturnErrors
{
    public static readonly Error SupplierRequired =
        Error.Validation(
            "PurchaseReturn.SupplierRequired",
            "Supplier is required.");


    public static readonly Error InvalidId =
        Error.Validation(
            "PurchaseReturn.InvalidId",
            "Purchase return item ID is required.");

    public static readonly Error PurchaseOrderRequired =
        Error.Validation(
            "PurchaseReturn.PurchaseOrderRequired",
            "Purchase order is required.");

    public static readonly Error ReturnNumberRequired =
        Error.Validation(
            "PurchaseReturn.ReturnNumberRequired",
            "Return number is required.");

    public static readonly Error InvalidReturnDate =
        Error.Validation(
            "PurchaseReturn.InvalidReturnDate",
            "Return date is invalid.");

    public static readonly Error ReturnReasonRequired =
        Error.Validation(
            "PurchaseReturn.ReturnReasonRequired",
            "Return reason is required.");

    public static readonly Error EmptyItems =
        Error.Validation(
            "PurchaseReturn.EmptyItems",
            "Purchase return must contain at least one item.");

    public static readonly Error DuplicateItem =
        Error.Conflict(
            "PurchaseReturn.DuplicateItem",
            "This goods receipt item already exists in the return.");

    public static readonly Error CannotModify =
        Error.Conflict(
            "PurchaseReturn.CannotModify",
            "Only draft purchase returns can be modified.");

    public static readonly Error CannotPost =
        Error.Conflict(
            "PurchaseReturn.CannotPost",
            "This purchase return cannot be posted.");

    public static readonly Error CannotCancel =
        Error.Conflict(
            "PurchaseReturn.CannotCancel",
            "Only draft purchase returns can be cancelled.");

    public static readonly Error InvalidTransition =
        Error.Conflict(
            "PurchaseReturn.InvalidTransition",
            "Invalid purchase return status transition.");

    public static readonly Error InvalidPostingData =
        Error.Validation(
            "PurchaseReturn.InvalidPostingData",
            "Posting user and posting date are required.");

    public static readonly Error NotFound =
        Error.NotFound(
            "PurchaseReturn.NotFound",
            "Purchase return was not found.");

    public static readonly Error ItemNotFound =
        Error.NotFound(
            "PurchaseReturn.ItemNotFound",
            "Purchase return item was not found.");
}