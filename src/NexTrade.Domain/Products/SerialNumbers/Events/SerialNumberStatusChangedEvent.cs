using NexTrade.Domain.Common;

namespace NexTrade.Domain.Products.SerialNumbers.Events;

public sealed class SerialNumberStatusChangedEvent : DomainEvent
{
    public Guid SerialNumberId { get; set; }
}