using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.PurchaseInvoices;

public sealed class PurchaseInvoiceItemReceiptAllocation : Entity
{
    public Guid GoodsReceiptItemId { get; private set; }

    public decimal AllocatedQuantity { get; private set; }

    private PurchaseInvoiceItemReceiptAllocation() { }

    private PurchaseInvoiceItemReceiptAllocation(
        Guid id,
        Guid goodsReceiptItemId,
        decimal allocatedQuantity)
        : base(id)
    {
        GoodsReceiptItemId = goodsReceiptItemId;
        AllocatedQuantity = allocatedQuantity;
    }

    public static Result<PurchaseInvoiceItemReceiptAllocation> Create(
        Guid id,
        Guid goodsReceiptItemId,
        decimal allocatedQuantity)
    {
        if (goodsReceiptItemId == Guid.Empty)
            return PurchaseInvoiceItemReceiptAllocationErrors
                .GoodsReceiptItemRequired;

        if (allocatedQuantity <= 0)
            return PurchaseInvoiceItemReceiptAllocationErrors
                .InvalidQuantity;

        return new PurchaseInvoiceItemReceiptAllocation(
            id,
            goodsReceiptItemId,
            allocatedQuantity);
    }
}