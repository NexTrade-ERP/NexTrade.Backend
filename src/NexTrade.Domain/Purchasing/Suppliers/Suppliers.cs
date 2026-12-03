using NexTrade.Domain.Common;
using NexTrade.Domain.Common.Results;

namespace NexTrade.Domain.Purchasing.Suppliers;

public sealed class Supplier : AuditableEntity
{
    public string? SupplierCode { get; private set; }

    public string? Name { get; private set; }

    public SupplierType SupplierType { get; private set; }

    public string? Country { get; private set; }

    public string? Phone { get; private set; }

    public string? Email { get; private set; }

    public string? Address { get; private set; }

    public Guid? DefaultCurrencyId { get; private set; }

    public string? TaxRegistrationNumber { get; private set; }

    public string? PaymentTerms { get; private set; }

    public bool IsActive { get; private set; }


    private Supplier()
    {
    }


    private Supplier(
        Guid id,
        string supplierCode,
        string name,
        SupplierType supplierType,
        string country,
        string? phone,
        string? email,
        string? address,
        Guid? defaultCurrencyId,
        string? taxRegistrationNumber,
        string? paymentTerms,
        bool isActive)
        : base(id)
    {
        SupplierCode = supplierCode;
        Name = name;
        SupplierType = supplierType;
        Country = country;
        Phone = phone;
        Email = email;
        Address = address;
        DefaultCurrencyId = defaultCurrencyId;
        TaxRegistrationNumber = taxRegistrationNumber;
        PaymentTerms = paymentTerms;
        IsActive = isActive;
    }


    public static Result<Supplier> Create(
        Guid id,
        string supplierCode,
        string name,
        SupplierType supplierType,
        string country,
        string? phone = null,
        string? email = null,
        string? address = null,
        Guid? defaultCurrencyId = null,
        string? taxRegistrationNumber = null,
        string? paymentTerms = null)
    {
        if (string.IsNullOrWhiteSpace(supplierCode))
        {
            return SupplierErrors.CodeRequired;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return SupplierErrors.NameRequired;
        }

        if (string.IsNullOrWhiteSpace(country))
        {
            return SupplierErrors.CountryRequired;
        }

        if (!Enum.IsDefined(supplierType))
        {
            return SupplierErrors.InvalidSupplierType;
        }

        return new Supplier(
            id,
            supplierCode.Trim().ToUpperInvariant(),
            name.Trim(),
            supplierType,
            country.Trim(),
            phone?.Trim(),
            email?.Trim(),
            address?.Trim(),
            defaultCurrencyId,
            taxRegistrationNumber?.Trim(),
            paymentTerms?.Trim(),
            isActive: true);
    }


    public Result<Updated> UpdateDetails(
        string supplierCode,
        string name,
        SupplierType supplierType,
        string country,
        string? phone,
        string? email,
        string? address,
        Guid? defaultCurrencyId,
        string? taxRegistrationNumber,
        string? paymentTerms)
    {
        if (string.IsNullOrWhiteSpace(supplierCode))
        {
            return SupplierErrors.CodeRequired;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return SupplierErrors.NameRequired;
        }

        if (string.IsNullOrWhiteSpace(country))
        {
            return SupplierErrors.CountryRequired;
        }

        if (!Enum.IsDefined(supplierType))
        {
            return SupplierErrors.InvalidSupplierType;
        }

        SupplierCode = supplierCode.Trim().ToUpperInvariant();
        Name = name.Trim();
        SupplierType = supplierType;
        Country = country.Trim();
        Phone = phone?.Trim();
        Email = email?.Trim();
        Address = address?.Trim();
        DefaultCurrencyId = defaultCurrencyId;
        TaxRegistrationNumber = taxRegistrationNumber?.Trim();
        PaymentTerms = paymentTerms?.Trim();

        return Result.Updated;
    }


    public void Activate()
    {
        IsActive = true;
    }


    public void Deactivate()
    {
        IsActive = false;
    }
}