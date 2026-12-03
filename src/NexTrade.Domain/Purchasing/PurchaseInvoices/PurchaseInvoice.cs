using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.PurchaseInvoices;

public sealed class PurchaseInvoice : AuditableEntity
{
    private readonly List<PurchaseInvoiceItem> _items = [];

    public Guid SupplierId { get; private set; }

    public Guid PurchaseOrderId { get; private set; }

    public string? InvoiceNumber { get; private set; }

    public DateTimeOffset InvoiceDate { get; private set; }

    public string? CurrencyCode { get; private set; }

    public decimal ExchangeRate { get; private set; }

    public PurchaseInvoiceStatus Status { get; private set; }

    public decimal Subtotal { get; private set; }

    public decimal TaxAmount { get; private set; }

    public decimal TotalAmount { get; private set; }

    public DateTimeOffset? PostedAtUtc { get; private set; }

    public string? PostedBy { get; private set; }

    public IReadOnlyCollection<PurchaseInvoiceItem> Items =>
        _items.AsReadOnly();

    private PurchaseInvoice() { }

    private PurchaseInvoice(
        Guid id,
        Guid supplierId,
        Guid purchaseOrderId,
        string invoiceNumber,
        DateTimeOffset invoiceDate,
        string currencyCode,
        decimal exchangeRate)
        : base(id)
    {
        SupplierId = supplierId;
        PurchaseOrderId = purchaseOrderId;
        InvoiceNumber = invoiceNumber;
        InvoiceDate = invoiceDate;
        CurrencyCode = currencyCode;
        ExchangeRate = exchangeRate;

        Status = PurchaseInvoiceStatus.Draft;
    }

    public static Result<PurchaseInvoice> Create(
        Guid id,
        Guid supplierId,
        Guid purchaseOrderId,
        string invoiceNumber,
        DateTimeOffset invoiceDate,
        string currencyCode,
        decimal exchangeRate)
    {
        if (supplierId == Guid.Empty)
            return PurchaseInvoiceErrors.SupplierRequired;

        if (purchaseOrderId == Guid.Empty)
            return PurchaseInvoiceErrors.PurchaseOrderRequired;

        if (string.IsNullOrWhiteSpace(invoiceNumber))
            return PurchaseInvoiceErrors.InvoiceNumberRequired;

        if (invoiceDate == default)
            return PurchaseInvoiceErrors.InvalidInvoiceDate;

        if (string.IsNullOrWhiteSpace(currencyCode))
            return PurchaseInvoiceErrors.InvalidCurrency;

        if (exchangeRate <= 0)
            return PurchaseInvoiceErrors.InvalidExchangeRate;

        return new PurchaseInvoice(
            id,
            supplierId,
            purchaseOrderId,
            invoiceNumber.Trim(),
            invoiceDate,
            currencyCode.Trim().ToUpperInvariant(),
            exchangeRate);
    }

    public Result<Updated> AddItem(PurchaseInvoiceItem item)
    {
        if (Status != PurchaseInvoiceStatus.Draft)
            return PurchaseInvoiceErrors.CannotModify;

        if (item is null)
            return PurchaseInvoiceItemErrors.PurchaseOrderItemRequired;

        if (_items.Any(x =>
            x.PurchaseOrderItemId == item.PurchaseOrderItemId))
        {
            return PurchaseInvoiceErrors.DuplicateItem;
        }

        _items.Add(item);

        RecalculateTotals();

        return Result.Updated;
    }

    public Result<Updated> RemoveItem(Guid itemId)
    {
        if (Status != PurchaseInvoiceStatus.Draft)
            return PurchaseInvoiceErrors.CannotModify;

        var item = _items.FirstOrDefault(x => x.Id == itemId);

        if (item is null)
            return PurchaseInvoiceItemErrors.NotFound;

        _items.Remove(item);

        RecalculateTotals();

        return Result.Updated;
    }

    public Result<Updated> Post(
        string postedBy,
        DateTimeOffset postedAtUtc)
    {
        if (Status != PurchaseInvoiceStatus.Draft)
            return PurchaseInvoiceErrors.CannotPost;

        if (_items.Count == 0)
            return PurchaseInvoiceErrors.EmptyItems;

        if (string.IsNullOrWhiteSpace(postedBy) ||
            postedAtUtc == default)
        {
            return PurchaseInvoiceErrors.InvalidPostingData;
        }

        foreach (var item in _items)
        {
            var allocationResult = item.ValidateAllocations();

            if (allocationResult.IsError)
                return allocationResult.Errors;
        }

        Status = PurchaseInvoiceStatus.Posted;

        PostedBy = postedBy.Trim();
        PostedAtUtc = postedAtUtc;

        return Result.Updated;
    }

    public Result<Updated> Cancel()
    {
        if (Status != PurchaseInvoiceStatus.Draft)
            return PurchaseInvoiceErrors.InvalidTransition;

        Status = PurchaseInvoiceStatus.Cancelled;

        return Result.Updated;
    }

    private void RecalculateTotals()
    {
        Subtotal = _items.Sum(x => x.Quantity * x.UnitCost);

        TaxAmount = _items.Sum(x => x.TaxAmount);

        TotalAmount = Subtotal + TaxAmount;
    }

    public Result<Updated> AddReceiptAllocation(
        Guid invoiceItemId,
        PurchaseInvoiceItemReceiptAllocation allocation)
    {
        if (Status != PurchaseInvoiceStatus.Draft)
            return PurchaseInvoiceErrors.CannotModify;

        var item = _items.FirstOrDefault(x => x.Id == invoiceItemId);

        if (item is null)
            return PurchaseInvoiceItemErrors.NotFound;

        return item.AddReceiptAllocation(allocation);
    }

    public Result<Updated> RemoveReceiptAllocation(
        Guid invoiceItemId,
        Guid allocationId)
    {
        if (Status != PurchaseInvoiceStatus.Draft)
            return PurchaseInvoiceErrors.CannotModify;

        var item = _items.FirstOrDefault(x => x.Id == invoiceItemId);

        if (item is null)
            return PurchaseInvoiceItemErrors.NotFound;

        return item.RemoveReceiptAllocation(allocationId);
    }
}