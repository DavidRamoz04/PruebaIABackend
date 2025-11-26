using System;
using financialApi.Domain.Exceptions;
using financialApi.Domain.ValueObjects;

namespace financialApi.Domain.Entities;

public class InvoiceItem
{
    private InvoiceItem()
    {
        Description = string.Empty;
    }

    private InvoiceItem(Guid invoiceItemId, Guid invoiceId, Guid chargeTypeId, string description, decimal quantity, Money unitAmount, Money totalAmount)
    {
        InvoiceItemId = invoiceItemId;
        InvoiceId = invoiceId;
        ChargeTypeId = chargeTypeId;
        Description = description;
        Quantity = quantity;
        UnitAmount = unitAmount;
        TotalAmount = totalAmount;
    }

    public Guid InvoiceItemId { get; private set; }
    public Guid InvoiceId { get; private set; }
    public Guid ChargeTypeId { get; private set; }
    public string Description { get; private set; }
    public decimal Quantity { get; private set; }
    public Money UnitAmount { get; private set; }
    public Money TotalAmount { get; private set; }

    public static InvoiceItem Create(Guid invoiceId, Guid chargeTypeId, string description, decimal quantity, decimal unitAmount)
    {
        if (invoiceId == Guid.Empty)
            throw new DomainException("La factura es obligatoria para el ítem.");

        if (chargeTypeId == Guid.Empty)
            throw new DomainException("El tipo de cargo es obligatorio para el ítem.");

        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("La descripción del ítem es obligatoria.");

        if (quantity <= 0)
            throw new DomainException("La cantidad debe ser mayor a cero.");

        if (unitAmount < 0)
            throw new DomainException("El valor unitario no puede ser negativo.");

        var unit = Money.EnsureNonNegative(unitAmount);
        var total = Money.EnsureNonNegative(quantity * unitAmount);

        return new InvoiceItem(Guid.NewGuid(), invoiceId, chargeTypeId, description.Trim(), quantity, unit, total);
    }

    public static InvoiceItem Restore(Guid invoiceItemId, Guid invoiceId, Guid chargeTypeId, string description, decimal quantity, Money unitAmount, Money totalAmount)
        => new(invoiceItemId, invoiceId, chargeTypeId, description, quantity, unitAmount, totalAmount);
}
