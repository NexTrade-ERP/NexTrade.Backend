using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.PurchaseOrders;

public sealed class PurchaseOrderItem : Entity
{
    public Guid ProductId { get; private set; }
    public Guid ProductVariantId { get; private set; }

    public decimal OrderedQuantity { get; private set; }
    public decimal UnitCost { get; private set; }

    public decimal DiscountAmount { get; private set; }
    public decimal TaxAmount { get; private set; }
    public decimal LineTotal { get; private set; }

    public decimal ReceivedQuantity { get; private set; }

    private PurchaseOrderItem() { }

    private PurchaseOrderItem(
        Guid id,
        Guid productId,
        Guid productVariantId,
        decimal orderedQuantity,
        decimal unitCost,
        decimal discountAmount,
        decimal taxAmount)
        : base(id)
    {
        ProductId = productId;
        ProductVariantId = productVariantId;
        OrderedQuantity = orderedQuantity;
        UnitCost = unitCost;
        DiscountAmount = discountAmount;
        TaxAmount = taxAmount;

        CalculateLineTotal();
    }

    public static Result<PurchaseOrderItem> Create(
        Guid id,
        Guid productId,
        Guid productVariantId,
        decimal orderedQuantity,
        decimal unitCost,
        decimal discountAmount = 0,
        decimal taxAmount = 0)
    {
        if (productId == Guid.Empty ||
            productVariantId == Guid.Empty)
            return PurchaseOrderItemErrors.ProductRequired;

        if (orderedQuantity <= 0)
            return PurchaseOrderItemErrors.InvalidQuantity;

        if (unitCost <= 0)
            return PurchaseOrderItemErrors.InvalidUnitCost;

        if (discountAmount < 0 ||
            discountAmount > orderedQuantity * unitCost)
            return PurchaseOrderItemErrors.InvalidDiscount;

        if (taxAmount < 0)
            return PurchaseOrderItemErrors.InvalidTax;

        return new PurchaseOrderItem(
            id,
            productId,
            productVariantId,
            orderedQuantity,
            unitCost,
            discountAmount,
            taxAmount);
    }

    internal Result<Updated> RegisterAcceptedQuantity(decimal quantity)
{
        if (quantity < 0)
            return PurchaseOrderItemErrors.InvalidReceivedQuantity;

        if (ReceivedQuantity + quantity > OrderedQuantity)
            return PurchaseOrderItemErrors.ReceivedQuantityExceedsOrdered;

        ReceivedQuantity += quantity;

        return Result.Updated;
    }

    private void CalculateLineTotal()
    {
        LineTotal =
            (OrderedQuantity * UnitCost)
            - DiscountAmount
            + TaxAmount;
    }
}