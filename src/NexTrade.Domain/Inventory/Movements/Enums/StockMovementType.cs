namespace NexTrade.Domain.Inventory.Movements.Enums;

public enum StockMovementType
{
    GoodsReceipt = 1,
    SalesInvoice = 2,
    SalesReturn = 3,
    PurchaseReturn = 4,
    TransferOut = 5,
    TransferIn = 6,
    AdjustmentIncrease = 7,
    AdjustmentDecrease = 8
}