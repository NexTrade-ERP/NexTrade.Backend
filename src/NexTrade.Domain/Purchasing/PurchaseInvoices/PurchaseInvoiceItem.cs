using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.PurchaseInvoices;

public sealed class PurchaseInvoiceItem : Entity
{
    private readonly List<PurchaseInvoiceItemReceiptAllocation>
        _receiptAllocations = [];

    public Guid PurchaseOrderItemId { get; private set; }

    public decimal Quantity { get; private set; }

    public decimal UnitCost { get; private set; }

    public decimal TaxAmount { get; private set; }

    public decimal LineTotal { get; private set; }

    public IReadOnlyCollection<PurchaseInvoiceItemReceiptAllocation>
        ReceiptAllocations => _receiptAllocations.AsReadOnly();

    private PurchaseInvoiceItem() { }

    private PurchaseInvoiceItem(
        Guid id,
        Guid purchaseOrderItemId,
        decimal quantity,
        decimal unitCost,
        decimal taxAmount)
        : base(id)
    {
        PurchaseOrderItemId = purchaseOrderItemId;
        Quantity = quantity;
        UnitCost = unitCost;
        TaxAmount = taxAmount;

        CalculateLineTotal();
    }

    public static Result<PurchaseInvoiceItem> Create(
        Guid id,
        Guid purchaseOrderItemId,
        decimal quantity,
        decimal unitCost,
        decimal taxAmount = 0)
    {
        if (purchaseOrderItemId == Guid.Empty)
            return PurchaseInvoiceItemErrors.PurchaseOrderItemRequired;

        if (quantity <= 0)
            return PurchaseInvoiceItemErrors.InvalidQuantity;

        if (unitCost <= 0)
            return PurchaseInvoiceItemErrors.InvalidUnitCost;

        if (taxAmount < 0)
            return PurchaseInvoiceItemErrors.InvalidTax;

        return new PurchaseInvoiceItem(
            id,
            purchaseOrderItemId,
            quantity,
            unitCost,
            taxAmount);
    }

    internal Result<Updated> AddReceiptAllocation(
        PurchaseInvoiceItemReceiptAllocation allocation)
    {
        if (allocation is null)
            return PurchaseInvoiceItemReceiptAllocationErrors
                .GoodsReceiptItemRequired;

        if (_receiptAllocations.Any(x =>
            x.GoodsReceiptItemId == allocation.GoodsReceiptItemId))
        {
            return PurchaseInvoiceItemErrors.DuplicateAllocation;
        }

        _receiptAllocations.Add(allocation);

        return Result.Updated;
    }
    
    internal Result<Updated> RemoveReceiptAllocation(Guid allocationId)
    {
        var allocation = _receiptAllocations
            .FirstOrDefault(x => x.Id == allocationId);

        if (allocation is null)
            return PurchaseInvoiceItemErrors.AllocationNotFound;

        _receiptAllocations.Remove(allocation);

        return Result.Updated;
    }

    internal Result<Updated> ValidateAllocations()
    {
        if (_receiptAllocations.Count == 0)
            return PurchaseInvoiceItemErrors.EmptyAllocations;

        var allocatedQuantity = _receiptAllocations.Sum(
            x => x.AllocatedQuantity);

        if (allocatedQuantity != Quantity)
            return PurchaseInvoiceItemErrors.AllocationQuantityMismatch;

        return Result.Updated;
    }

    private void CalculateLineTotal()
    {
        LineTotal = (Quantity * UnitCost) + TaxAmount;
    }
}