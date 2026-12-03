namespace NexTrade.Domain.Purchasing.PurchaseOrders;

public enum PurchaseOrderStatus
{
    Draft = 1,
    Pending = 2,
    Approved = 3,
    Rejected = 4,
    PartiallyReceived = 5,
    FullyReceived = 6,
    Cancelled = 7,
    Closed = 8
}