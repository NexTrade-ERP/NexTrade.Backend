using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.GoodsReceipts;

public sealed class GoodsReceiptItem : Entity
{
    public Guid PurchaseOrderItemId { get; private set; }
    public Guid WarehouseId { get; private set; }

    public decimal ReceivedQuantity { get; private set; }
    public decimal AcceptedQuantity { get; private set; }
    public decimal RejectedQuantity { get; private set; }

    public InspectionStatus InspectionStatus { get; private set; }

    private GoodsReceiptItem() { }

    private GoodsReceiptItem(
        Guid id,
        Guid purchaseOrderItemId,
        Guid warehouseId,
        decimal receivedQuantity)
        : base(id)
    {
        PurchaseOrderItemId = purchaseOrderItemId;
        WarehouseId = warehouseId;
        ReceivedQuantity = receivedQuantity;

        InspectionStatus = InspectionStatus.Pending;
    }

    public static Result<GoodsReceiptItem> Create(
        Guid id,
        Guid purchaseOrderItemId,
        Guid warehouseId,
        decimal receivedQuantity)
    {
        if (purchaseOrderItemId == Guid.Empty)
            return GoodsReceiptItemErrors.PurchaseOrderItemRequired;

        if (warehouseId == Guid.Empty)
            return GoodsReceiptItemErrors.WarehouseRequired;

        if (receivedQuantity <= 0)
            return GoodsReceiptItemErrors.InvalidQuantity;

        return new GoodsReceiptItem(
            id,
            purchaseOrderItemId,
            warehouseId,
            receivedQuantity);
    }

    public Result<Updated> CompleteInspection(
        decimal acceptedQuantity,
        decimal rejectedQuantity)
    {
        if (InspectionStatus != InspectionStatus.Pending)
            return GoodsReceiptItemErrors.InspectionAlreadyCompleted;

        if (acceptedQuantity < 0 ||
            rejectedQuantity < 0 ||
            acceptedQuantity + rejectedQuantity != ReceivedQuantity)
        {
            return GoodsReceiptItemErrors.InvalidInspectionQuantities;
        }

        AcceptedQuantity = acceptedQuantity;
        RejectedQuantity = rejectedQuantity;

        if (acceptedQuantity == ReceivedQuantity)
            InspectionStatus = InspectionStatus.Passed;
        else if (rejectedQuantity == ReceivedQuantity)
            InspectionStatus = InspectionStatus.Failed;
        else
            InspectionStatus = InspectionStatus.PartiallyPassed;

        return Result.Updated;
    }
}