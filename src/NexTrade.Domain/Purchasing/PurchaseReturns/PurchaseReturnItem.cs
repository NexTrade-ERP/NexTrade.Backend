using NexTrade.Domain.Common.Results;
using NexTrade.Domain.Common;

namespace NexTrade.Domain.Purchasing.PurchaseReturns;

public sealed class PurchaseReturnItem : Entity
{
    public Guid GoodsReceiptItemId { get; private set; }

    public decimal ReturnedQuantity { get; private set; }

    public decimal UnitCost { get; private set; }

    public decimal LineTotal { get; private set; }

    public string ReturnReason { get; private set; } = string.Empty;

    private PurchaseReturnItem()
    {
    }

    private PurchaseReturnItem(
        Guid id,
        Guid goodsReceiptItemId,
        decimal returnedQuantity,
        decimal unitCost,
        string returnReason):base(id)
    {
        GoodsReceiptItemId = goodsReceiptItemId;
        ReturnedQuantity = returnedQuantity;
        UnitCost = unitCost;
        ReturnReason = returnReason;

        RecalculateLineTotal();
    }

    public static Result<PurchaseReturnItem> Create(
        Guid id,
        Guid goodsReceiptItemId,
        decimal returnedQuantity,
        decimal unitCost,
        string returnReason)
    {

        if (id == Guid.Empty)
            return PurchaseReturnItemErrors.InvalidId;

        if (goodsReceiptItemId == Guid.Empty)
            return PurchaseReturnItemErrors.GoodsReceiptItemRequired;

        if (returnedQuantity <= 0)
            return PurchaseReturnItemErrors.InvalidQuantity;

        if (unitCost <= 0)
            return PurchaseReturnItemErrors.InvalidUnitCost;

        if (string.IsNullOrWhiteSpace(returnReason))
            return PurchaseReturnItemErrors.InvalidReturnReason;

        var item = new PurchaseReturnItem(
            id,
            goodsReceiptItemId,
            returnedQuantity,
            unitCost,
            returnReason.Trim());

        return item;
    }

    private void RecalculateLineTotal()
    {
        LineTotal = ReturnedQuantity * UnitCost;
    }
}