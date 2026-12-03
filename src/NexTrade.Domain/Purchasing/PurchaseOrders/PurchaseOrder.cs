using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.PurchaseOrders;

public sealed class PurchaseOrder : AuditableEntity
{
    private readonly List<PurchaseOrderItem> _items = [];

    public Guid SupplierId { get; private set; }

    public string? OrderNumber { get; private set; }
    public DateTimeOffset OrderDate { get; private set; }

    public string? CurrencyCode { get; private set; }
    public decimal ExchangeRate { get; private set; }

    public PurchaseOrderStatus Status { get; private set; }

    public decimal Subtotal { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal TaxAmount { get; private set; }
    public decimal TotalAmount { get; private set; }

    public string? Notes { get; private set; }

    public DateTimeOffset? SubmittedAtUtc { get; private set; }
    public string? SubmittedBy { get; private set; }

    public DateTimeOffset? ApprovedAtUtc { get; private set; }
    public string? ApprovedBy { get; private set; }

    public DateTimeOffset? RejectedAtUtc { get; private set; }
    public string? RejectedBy { get; private set; }
    public string? RejectionReason { get; private set; }

    public IReadOnlyCollection<PurchaseOrderItem> Items =>
        _items.AsReadOnly();

    private PurchaseOrder() { }

    private PurchaseOrder(
        Guid id,
        Guid supplierId,
        string orderNumber,
        DateTimeOffset orderDate,
        string currencyCode,
        decimal exchangeRate,
        string? notes)
        : base(id)
    {
        SupplierId = supplierId;
        OrderNumber = orderNumber;
        OrderDate = orderDate;
        CurrencyCode = currencyCode;
        ExchangeRate = exchangeRate;
        Notes = notes;

        Status = PurchaseOrderStatus.Draft;
    }

    public static Result<PurchaseOrder> Create(
        Guid id,
        Guid supplierId,
        string orderNumber,
        DateTimeOffset orderDate,
        string currencyCode,
        decimal exchangeRate,
        string? notes = null)
    {
        if (supplierId == Guid.Empty)
            return PurchaseOrderErrors.SupplierRequired;

        if (string.IsNullOrWhiteSpace(orderNumber))
            return PurchaseOrderErrors.OrderNumberRequired;

        if (orderDate == default)
            return PurchaseOrderErrors.InvalidOrderDate;

        if (string.IsNullOrWhiteSpace(currencyCode))
            return PurchaseOrderErrors.InvalidCurrency;

        if (exchangeRate <= 0)
            return PurchaseOrderErrors.InvalidExchangeRate;

        return new PurchaseOrder(
            id,
            supplierId,
            orderNumber.Trim().ToUpperInvariant(),
            orderDate,
            currencyCode.Trim().ToUpperInvariant(),
            exchangeRate,
            notes?.Trim());
    }

    public Result<Updated> AddItem(PurchaseOrderItem item)
    {
        if (!CanModify())
            return PurchaseOrderErrors.CannotModify;

        if (item is null)
            return PurchaseOrderItemErrors.ProductRequired;

        if (_items.Any(x =>
            x.ProductVariantId == item.ProductVariantId))
            return PurchaseOrderErrors.DuplicateVariant;

        _items.Add(item);

        RecalculateTotals();

        return Result.Updated;
    }

    public Result<Updated> RemoveItem(Guid itemId)
    {
        if (!CanModify())
            return PurchaseOrderErrors.CannotModify;

        var item = _items.FirstOrDefault(x => x.Id == itemId);

        if (item is null)
            return PurchaseOrderItemErrors.NotFound;

        _items.Remove(item);

        RecalculateTotals();

        return Result.Updated;
    }

    public Result<Updated> UpdateNotes(string? notes)
    {
        if (!CanModify())
            return PurchaseOrderErrors.CannotModify;

        Notes = notes?.Trim();

        return Result.Updated;
    }

    public Result<Updated> SubmitForApproval(
        string submittedBy,
        DateTimeOffset submittedAtUtc)
    {
        if (Status != PurchaseOrderStatus.Draft &&
            Status != PurchaseOrderStatus.Rejected)
            return PurchaseOrderErrors.InvalidTransition;

        if (_items.Count == 0)
            return PurchaseOrderErrors.EmptyItems;

        if (string.IsNullOrWhiteSpace(submittedBy) ||
            submittedAtUtc == default)
            return PurchaseOrderErrors.InvalidApprovalData;

        Status = PurchaseOrderStatus.Pending;

        SubmittedBy = submittedBy.Trim();
        SubmittedAtUtc = submittedAtUtc;

        // Clear previous rejection information when resubmitting.
        RejectedBy = null;
        RejectedAtUtc = null;
        RejectionReason = null;

        return Result.Updated;
    }

    public Result<Updated> Approve(
        string approvedBy,
        DateTimeOffset approvedAtUtc)
    {
        if (Status != PurchaseOrderStatus.Pending)
            return PurchaseOrderErrors.CannotApprove;

        if (string.IsNullOrWhiteSpace(approvedBy) ||
            approvedAtUtc == default)
            return PurchaseOrderErrors.InvalidApprovalData;

        Status = PurchaseOrderStatus.Approved;

        ApprovedBy = approvedBy.Trim();
        ApprovedAtUtc = approvedAtUtc;

        return Result.Updated;
    }

    public Result<Updated> Reject(
        string rejectedBy,
        string reason,
        DateTimeOffset rejectedAtUtc)
    {
        if (Status != PurchaseOrderStatus.Pending)
            return PurchaseOrderErrors.CannotReject;

        if (string.IsNullOrWhiteSpace(reason))
            return PurchaseOrderErrors.RejectionReasonRequired;

        if (string.IsNullOrWhiteSpace(rejectedBy) ||
            rejectedAtUtc == default)
            return PurchaseOrderErrors.InvalidApprovalData;

        Status = PurchaseOrderStatus.Rejected;

        RejectedBy = rejectedBy.Trim();
        RejectedAtUtc = rejectedAtUtc;
        RejectionReason = reason.Trim();

        return Result.Updated;
    }

    private bool CanModify()
    {
        return Status == PurchaseOrderStatus.Draft ||
               Status == PurchaseOrderStatus.Rejected;
    }


    public Result<Updated> RegisterAcceptedQuantities(
    IReadOnlyDictionary<Guid, decimal> acceptedQuantities)
    {
        if (Status != PurchaseOrderStatus.Approved &&
            Status != PurchaseOrderStatus.PartiallyReceived)
        {
            return PurchaseOrderErrors.CannotReceive;
        }

        if (acceptedQuantities is null ||
            acceptedQuantities.Count == 0 ||
            acceptedQuantities.Any(x =>
                x.Key == Guid.Empty || x.Value < 0))
        {
            return PurchaseOrderErrors.InvalidReceivedQuantities;
        }

        // Validate all items first, before modifying anything.
        foreach (var entry in acceptedQuantities)
        {
            var item = _items.FirstOrDefault(x => x.Id == entry.Key);

            if (item is null)
                return PurchaseOrderErrors.PurchaseOrderItemNotFound;

            if (item.ReceivedQuantity + entry.Value > item.OrderedQuantity)
                return PurchaseOrderItemErrors.ReceivedQuantityExceedsOrdered;
        }

        // Apply quantities only after all validations pass.
        foreach (var entry in acceptedQuantities)
        {
            var item = _items.First(x => x.Id == entry.Key);

            var result = item.RegisterAcceptedQuantity(entry.Value);

            if (result.IsError)
                return result;
        }

        if (_items.All(x => x.ReceivedQuantity == x.OrderedQuantity))
        {
            Status = PurchaseOrderStatus.FullyReceived;
        }
        else if (_items.Any(x => x.ReceivedQuantity > 0))
        {
            Status = PurchaseOrderStatus.PartiallyReceived;
        }

        return Result.Updated;
    }
    private void RecalculateTotals()
    {
        Subtotal = _items.Sum(x =>
            x.OrderedQuantity * x.UnitCost);

        DiscountAmount = _items.Sum(x => x.DiscountAmount);

        TaxAmount = _items.Sum(x => x.TaxAmount);

        TotalAmount =
            Subtotal - DiscountAmount + TaxAmount;
    }
}