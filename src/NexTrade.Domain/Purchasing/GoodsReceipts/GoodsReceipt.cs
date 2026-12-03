using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.GoodsReceipts;

public sealed class GoodsReceipt : AuditableEntity
{
    private readonly List<GoodsReceiptItem> _items = [];

    public Guid PurchaseOrderId { get; private set; }

    public string? ReceiptNumber { get; private set; }

    public DateTimeOffset ReceiptDate { get; private set; }

    public GoodsReceiptStatus Status { get; private set; }

    public string? Notes { get; private set; }

    public DateTimeOffset? PostedAtUtc { get; private set; }

    public string? PostedBy { get; private set; }

    public IReadOnlyCollection<GoodsReceiptItem> Items =>
        _items.AsReadOnly();

    private GoodsReceipt() { }

    private GoodsReceipt(
        Guid id,
        Guid purchaseOrderId,
        string receiptNumber,
        DateTimeOffset receiptDate,
        string? notes)
        : base(id)
    {
        PurchaseOrderId = purchaseOrderId;
        ReceiptNumber = receiptNumber;
        ReceiptDate = receiptDate;
        Notes = notes;

        Status = GoodsReceiptStatus.Draft;
    }

    public static Result<GoodsReceipt> Create(
        Guid id,
        Guid purchaseOrderId,
        string receiptNumber,
        DateTimeOffset receiptDate,
        string? notes = null)
    {
        if (purchaseOrderId == Guid.Empty)
            return GoodsReceiptErrors.PurchaseOrderRequired;

        if (string.IsNullOrWhiteSpace(receiptNumber))
            return GoodsReceiptErrors.ReceiptNumberRequired;

        if (receiptDate == default)
            return GoodsReceiptErrors.InvalidReceiptDate;

        return new GoodsReceipt(
            id,
            purchaseOrderId,
            receiptNumber.Trim().ToUpperInvariant(),
            receiptDate,
            notes?.Trim());
    }

    public Result<Updated> AddItem(GoodsReceiptItem item)
    {
        if (Status != GoodsReceiptStatus.Draft)
            return GoodsReceiptErrors.CannotModify;

        if (item is null)
            return GoodsReceiptItemErrors.PurchaseOrderItemRequired;

        if (_items.Any(x =>
            x.PurchaseOrderItemId == item.PurchaseOrderItemId &&
            x.WarehouseId == item.WarehouseId))
        {
            return GoodsReceiptErrors.DuplicateItem;
        }

        _items.Add(item);

        return Result.Updated;
    }

    public Result<Updated> RemoveItem(Guid itemId)
    {
        if (Status != GoodsReceiptStatus.Draft)
            return GoodsReceiptErrors.CannotModify;

        var item = _items.FirstOrDefault(x => x.Id == itemId);

        if (item is null)
            return GoodsReceiptErrors.ItemNotFound;

        _items.Remove(item);

        return Result.Updated;
    }

    public Result<Updated> UpdateNotes(string? notes)
    {
        if (Status != GoodsReceiptStatus.Draft)
            return GoodsReceiptErrors.CannotModify;

        Notes = notes?.Trim();

        return Result.Updated;
    }

    public Result<Updated> Post(
        string postedBy,
        DateTimeOffset postedAtUtc)
    {
        if (Status != GoodsReceiptStatus.Draft)
            return GoodsReceiptErrors.CannotPost;

        if (_items.Count == 0)
            return GoodsReceiptErrors.EmptyItems;

        if (_items.Any(x =>
            x.InspectionStatus == InspectionStatus.Pending))
        {
            return GoodsReceiptItemErrors.InspectionNotCompleted;
        }

        if (string.IsNullOrWhiteSpace(postedBy) ||
            postedAtUtc == default)
        {
            return GoodsReceiptErrors.InvalidPostingData;
        }

        Status = GoodsReceiptStatus.Posted;

        PostedBy = postedBy.Trim();
        PostedAtUtc = postedAtUtc;

        return Result.Updated;
    }

    public Result<Updated> Cancel()
    {
        if (Status != GoodsReceiptStatus.Draft)
            return GoodsReceiptErrors.InvalidTransition;

        Status = GoodsReceiptStatus.Cancelled;

        return Result.Updated;
    }
}