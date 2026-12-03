using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.PurchaseReturns;

public sealed class PurchaseReturn : AuditableEntity
{
    private readonly List<PurchaseReturnItem> _items = [];

    public Guid SupplierId { get; private set; }

    public Guid PurchaseOrderId { get; private set; }

    public string ReturnNumber { get; private set; } = string.Empty;

    public DateTime ReturnDate { get; private set; }

    public PurchaseReturnStatus Status { get; private set; }

    public string ReturnReason { get; private set; } = string.Empty;

    public string? Notes { get; private set; }

    public decimal TotalAmount { get; private set; }

    public DateTime? PostedAtUtc { get; private set; }

    public Guid? PostedBy { get; private set; }

    public IReadOnlyCollection<PurchaseReturnItem> Items =>
        _items.AsReadOnly();

    private PurchaseReturn()
    {
    }

    private PurchaseReturn(
        Guid id,
        Guid supplierId,
        Guid purchaseOrderId,
        string returnNumber,
        DateTime returnDate,
        string returnReason,
        string? notes) : base(id)
    {
        SupplierId = supplierId;
        PurchaseOrderId = purchaseOrderId;
        ReturnNumber = returnNumber;
        ReturnDate = returnDate;
        ReturnReason = returnReason;
        Notes = notes;
        Status = PurchaseReturnStatus.Draft;
    }

    public static Result<PurchaseReturn> Create(
        Guid id,
        Guid supplierId,
        Guid purchaseOrderId,
        string returnNumber,
        DateTime returnDate,
        string returnReason,
        string? notes = null)
    {
        if (id == Guid.Empty)
            return PurchaseReturnItemErrors.InvalidId;

        if (supplierId == Guid.Empty)
            return PurchaseReturnErrors.SupplierRequired;

        if (purchaseOrderId == Guid.Empty)
            return PurchaseReturnErrors.PurchaseOrderRequired;

        if (string.IsNullOrWhiteSpace(returnNumber))
            return PurchaseReturnErrors.ReturnNumberRequired;

        if (returnDate == default)
            return PurchaseReturnErrors.InvalidReturnDate;

        if (string.IsNullOrWhiteSpace(returnReason))
            return PurchaseReturnErrors.ReturnReasonRequired;

        var purchaseReturn = new PurchaseReturn(
            id,
            supplierId,
            purchaseOrderId,
            returnNumber.Trim(),
            returnDate,
            returnReason.Trim(),
            notes?.Trim());

        return purchaseReturn;
    }

    public Result<Updated> AddItem(
        Guid goodsReceiptItemId,
        decimal returnedQuantity,
        decimal unitCost,
        string returnReason)
    {
        if (!CanModify())
            return PurchaseReturnErrors.CannotModify;

        if (_items.Any(x =>
                x.GoodsReceiptItemId == goodsReceiptItemId))
        {
            return PurchaseReturnErrors.DuplicateItem;
        }

        var itemResult = PurchaseReturnItem.Create(
            Guid.NewGuid(),
            goodsReceiptItemId,
            returnedQuantity,
            unitCost,
            returnReason);

        if (itemResult.IsError)
            return itemResult.Errors;

        _items.Add(itemResult.Value);

        RecalculateTotal();

        return Result.Updated;
    }

    public Result<Updated> RemoveItem(Guid itemId)
    {
        if (!CanModify())
            return PurchaseReturnErrors.CannotModify;

        var item = _items.FirstOrDefault(x => x.Id == itemId);

        if (item is null)
            return PurchaseReturnErrors.ItemNotFound;

        _items.Remove(item);

        RecalculateTotal();

        return Result.Updated;
    }

    public Result<Updated> UpdateNotes(string? notes)
    {
        if (!CanModify())
            return PurchaseReturnErrors.CannotModify;

        Notes = notes?.Trim();

        return Result.Updated;
    }

    public Result<Updated> Post(
        DateTime postedAtUtc,
        Guid postedBy)
    {
        if (Status != PurchaseReturnStatus.Draft)
            return PurchaseReturnErrors.CannotPost;

        if (_items.Count == 0)
            return PurchaseReturnErrors.EmptyItems;

        if (postedAtUtc == default || postedBy == Guid.Empty)
            return PurchaseReturnErrors.InvalidPostingData;

        RecalculateTotal();

        Status = PurchaseReturnStatus.Posted;
        PostedAtUtc = postedAtUtc;
        PostedBy = postedBy;

        return Result.Updated;
    }

    public Result<Updated> Cancel()
    {
        if (Status != PurchaseReturnStatus.Draft)
            return PurchaseReturnErrors.CannotCancel;

        Status = PurchaseReturnStatus.Cancelled;

        return Result.Updated;
    }

    public bool CanModify()
    {
        return Status == PurchaseReturnStatus.Draft;
    }

    private void RecalculateTotal()
    {
        TotalAmount = _items.Sum(x => x.LineTotal);
    }
}