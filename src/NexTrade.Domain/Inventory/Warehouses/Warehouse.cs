using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;
using NexTrade.Domain.Inventory.Balances;
using NexTrade.Domain.Inventory.Movements;
using NexTrade.Domain.Products.SerialNumbers;

namespace NexTrade.Domain.Inventory.Warehouses;

public sealed class Warehouse : AuditableEntity
{
    public string? Code { get; private set; }
    public string? Name { get; private set; }
    public string? Location { get; private set; }
    public bool IsActive { get; private set; }

    private readonly List<StockBalance> _stockBalances = [];
    public IEnumerable<StockBalance> StockBalances => _stockBalances.AsReadOnly();

    private readonly List<StockMovement> _stockMovements = [];
    public IEnumerable<StockMovement> StockMovements => _stockMovements.AsReadOnly();

    private readonly List<ProductSerialNumber> _serialNumbers = [];
    public IEnumerable<ProductSerialNumber> SerialNumbers => _serialNumbers.AsReadOnly();

    private Warehouse() { }

    private Warehouse(Guid id, string code, string name, string? location, bool isActive)
        : base(id)
    {
        Code = code;
        Name = name;
        Location = location;
        IsActive = isActive;
    }

    public static Result<Warehouse> Create(Guid id, string code, string name, string? location = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return WarehouseErrors.CodeRequired;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return WarehouseErrors.NameRequired;
        }

        return new Warehouse(id, code.Trim().ToUpperInvariant(), name.Trim(), location?.Trim(), isActive: true);
    }

    public Result<Updated> Update(string code, string name, string? location)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return WarehouseErrors.CodeRequired;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return WarehouseErrors.NameRequired;
        }

        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
        Location = location?.Trim();

        return Result.Updated;
    }

    public void Activate() => IsActive = true;

    public Result<Updated> Deactivate()
    {
        if (_stockBalances.Any(sb => sb.QuantityOnHand > 0))
        {
            return WarehouseErrors.CannotDeactivateWithStock;
        }

        IsActive = false;
        return Result.Updated;
    }
}