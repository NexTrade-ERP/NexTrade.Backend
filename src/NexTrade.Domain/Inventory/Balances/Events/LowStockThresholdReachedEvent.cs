using NexTrade.Domain.Common;

namespace NexTrade.Domain.Inventory.Balances.Events;

public sealed class LowStockThresholdReachedEvent : DomainEvent
{
    public Guid StockBalanceId { get; set; }
}