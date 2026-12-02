using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;
using NexTrade.Domain.Inventory.Warehouses;
using NexTrade.Domain.Products.Catalog;
using NexTrade.Domain.Products.SerialNumbers.Events;

namespace NexTrade.Domain.Products.SerialNumbers;

public sealed class ProductSerialNumber : AuditableEntity
{
    public static class SerialStatuses
    {
        public const string InStock = "InStock";
        public const string InTransit = "InTransit";
        public const string Sold = "Sold";
        public const string Quarantine = "Quarantine";
        public const string ReturnedToSupplier = "ReturnedToSupplier";
        public const string Scrapped = "Scrapped";
    }

    public Guid ProductId { get; private set; }
    public Guid? ProductVariantId { get; private set; }
    public Guid? WarehouseId { get; private set; }
    public string? SerialNumber { get; private set; }
    public string? Status { get; private set; }
    public DateTimeOffset? ReceivedAt { get; private set; }
    public DateTimeOffset? DispatchedAt { get; private set; }

    public Product? Product { get; set; }
    public ProductVariant? ProductVariant { get; set; }
    public Warehouse? Warehouse { get; set; }

    private ProductSerialNumber() { }

    private ProductSerialNumber(
        Guid id,
        Guid productId,
        Guid? productVariantId,
        Guid? warehouseId,
        string serialNumber,
        string status,
        DateTimeOffset? receivedAt,
        DateTimeOffset? dispatchedAt)
        : base(id)
    {
        ProductId = productId;
        ProductVariantId = productVariantId;
        WarehouseId = warehouseId;
        SerialNumber = serialNumber;
        Status = status;
        ReceivedAt = receivedAt;
        DispatchedAt = dispatchedAt;
    }

    public static Result<ProductSerialNumber> ReceiveIntoWarehouse(
        Guid id,
        Guid productId,
        Guid warehouseId,
        string serialNumber,
        Guid? productVariantId = null,
        DateTimeOffset? receivedAt = null)
    {
        if (productId == Guid.Empty)
        {
            return ProductSerialNumberErrors.ProductRequired;
        }

        if (warehouseId == Guid.Empty)
        {
            return ProductSerialNumberErrors.WarehouseRequired;
        }

        if (string.IsNullOrWhiteSpace(serialNumber))
        {
            return ProductSerialNumberErrors.SerialNumberRequired;
        }

        var entity = new ProductSerialNumber(
            id,
            productId,
            productVariantId,
            warehouseId,
            serialNumber.Trim().ToUpperInvariant(),
            SerialStatuses.InStock,
            receivedAt ?? DateTimeOffset.UtcNow,
            dispatchedAt: null);

        entity.AddDomainEvent(new SerialNumberStatusChangedEvent { SerialNumberId = entity.Id });

        return entity;
    }

    public Result<Updated> DispatchForSale(DateTimeOffset? dispatchedAt = null)
    {
        if (Status != SerialStatuses.InStock || !WarehouseId.HasValue)
        {
            return ProductSerialNumberErrors.NotAvailableForSale;
        }

        Status = SerialStatuses.Sold;
        WarehouseId = null;
        DispatchedAt = dispatchedAt ?? DateTimeOffset.UtcNow;

        AddDomainEvent(new SerialNumberStatusChangedEvent { SerialNumberId = Id });

        return Result.Updated;
    }

    public Result<Updated> DispatchForTransfer()
    {
        if (Status != SerialStatuses.InStock || !WarehouseId.HasValue)
        {
            return ProductSerialNumberErrors.CannotTransfer;
        }

        Status = SerialStatuses.InTransit;
        WarehouseId = null;

        AddDomainEvent(new SerialNumberStatusChangedEvent { SerialNumberId = Id });

        return Result.Updated;
    }

    public Result<Updated> ReceiveFromTransfer(Guid destinationWarehouseId, DateTimeOffset? receivedAt = null)
    {
        if (destinationWarehouseId == Guid.Empty)
        {
            return ProductSerialNumberErrors.WarehouseRequired;
        }

        if (Status != SerialStatuses.InTransit)
        {
            return ProductSerialNumberErrors.NotInTransit;
        }

        Status = SerialStatuses.InStock;
        WarehouseId = destinationWarehouseId;
        ReceivedAt = receivedAt ?? DateTimeOffset.UtcNow;

        AddDomainEvent(new SerialNumberStatusChangedEvent { SerialNumberId = Id });

        return Result.Updated;
    }

    public Result<Updated> ProcessSalesReturn(Guid warehouseId, bool isResalable)
    {
        if (warehouseId == Guid.Empty)
        {
            return ProductSerialNumberErrors.WarehouseRequired;
        }

        if (Status != SerialStatuses.Sold)
        {
            return ProductSerialNumberErrors.NotSold;
        }

        WarehouseId = warehouseId;
        DispatchedAt = null;
        Status = isResalable ? SerialStatuses.InStock : SerialStatuses.Quarantine;

        AddDomainEvent(new SerialNumberStatusChangedEvent { SerialNumberId = Id });

        return Result.Updated;
    }

    public Result<Updated> ReturnToSupplier(DateTimeOffset? dispatchedAt = null)
    {
        if (Status != SerialStatuses.InStock && Status != SerialStatuses.Quarantine)
        {
            return ProductSerialNumberErrors.CannotReturnToSupplier;
        }

        Status = SerialStatuses.ReturnedToSupplier;
        WarehouseId = null;
        DispatchedAt = dispatchedAt ?? DateTimeOffset.UtcNow;

        AddDomainEvent(new SerialNumberStatusChangedEvent { SerialNumberId = Id });

        return Result.Updated;
    }

    public Result<Updated> MarkAsScrapped()
    {
        if (Status == SerialStatuses.Sold || Status == SerialStatuses.ReturnedToSupplier)
        {
            return ProductSerialNumberErrors.CannotScrap;
        }

        Status = SerialStatuses.Scrapped;
        WarehouseId = null;

        AddDomainEvent(new SerialNumberStatusChangedEvent { SerialNumberId = Id });

        return Result.Updated;
    }
}