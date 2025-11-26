using System;
using System.Collections.Generic;
using System.Linq;
using financialApi.Domain.Exceptions;
using financialApi.Domain.ValueObjects;

namespace financialApi.Domain.Entities;

public class Invoice
{
    private readonly List<InvoiceItem> _items = new();

    private Invoice()
    {
        Prefix = string.Empty;
        InvoiceNumber = string.Empty;
        InvoiceCode = string.Empty;
        TotalAmount = Money.Zero;
    }

    private Invoice(Guid invoiceId,
        Guid residentId,
        Guid invoiceStatusId,
        string prefix,
        string invoiceNumber,
        DateOnly issueDate,
        DateOnly dueDate,
        DateOnly cutoffDate,
        Money totalAmount,
        string? observation,
        DateTime createdAt,
        DateTime updatedAt)
    {
        InvoiceId = invoiceId;
        ResidentId = residentId;
        InvoiceStatusId = invoiceStatusId;
        Prefix = prefix;
        InvoiceNumber = invoiceNumber;
        InvoiceCode = GenerateInvoiceCode(prefix, invoiceNumber);
        IssueDate = issueDate;
        DueDate = dueDate;
        CutoffDate = cutoffDate;
        TotalAmount = totalAmount;
        Observation = observation;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Guid InvoiceId { get; private set; }
    public Guid ResidentId { get; private set; }
    public Guid InvoiceStatusId { get; private set; }
    public string Prefix { get; private set; }
    public string InvoiceNumber { get; private set; }
    public string InvoiceCode { get; private set; }
    public DateOnly IssueDate { get; private set; }
    public DateOnly DueDate { get; private set; }
    public DateOnly CutoffDate { get; private set; }
    public Money TotalAmount { get; private set; }
    public string? Observation { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public IReadOnlyCollection<InvoiceItem> Items => _items.AsReadOnly();

    public static Invoice Create(Guid residentId,
        Guid invoiceStatusId,
        string prefix,
        string invoiceNumber,
        DateOnly issueDate,
        DateOnly dueDate,
        DateOnly cutoffDate,
        string? observation,
        DateTime utcNow)
    {
        if (residentId == Guid.Empty)
            throw new DomainException("El residente es obligatorio para la factura.");

        if (invoiceStatusId == Guid.Empty)
            throw new DomainException("El estado de la factura es obligatorio.");

        if (string.IsNullOrWhiteSpace(prefix))
            throw new DomainException("El prefijo de la factura es obligatorio.");

        if (string.IsNullOrWhiteSpace(invoiceNumber))
            throw new DomainException("El número de la factura es obligatorio.");

        if (dueDate < issueDate)
            throw new DomainException("La fecha de vencimiento no puede ser anterior a la fecha de emisión.");

        if (cutoffDate > dueDate)
            throw new DomainException("La fecha de corte no puede ser posterior a la fecha de vencimiento.");

        var initialAmount = Money.Zero;

        return new Invoice(Guid.NewGuid(), residentId, invoiceStatusId, prefix.Trim(), invoiceNumber.Trim(), issueDate,
            dueDate, cutoffDate, initialAmount, string.IsNullOrWhiteSpace(observation) ? null : observation.Trim(), utcNow, utcNow);
    }

    public void AddItem(Guid chargeTypeId, string description, decimal quantity, decimal unitAmount)
    {
        if (chargeTypeId == Guid.Empty)
            throw new DomainException("El tipo de cargo es obligatorio para el ítem de factura.");

        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("La descripción del ítem es obligatoria.");

        if (quantity <= 0)
            throw new DomainException("La cantidad debe ser mayor a cero.");

        if (unitAmount < 0)
            throw new DomainException("El valor unitario no puede ser negativo.");

        var item = InvoiceItem.Create(InvoiceId, chargeTypeId, description.Trim(), quantity, unitAmount);
        _items.Add(item);
        RecalculateTotal();
    }

    public void SetItems(IEnumerable<InvoiceItem> items, bool updateTimestamp = true)
    {
        _items.Clear();
        _items.AddRange(items);
        RecalculateTotal(updateTimestamp);
    }

    public void ClearItems()
    {
        _items.Clear();
        TotalAmount = Money.Zero;
    }

    public void SetStatus(Guid invoiceStatusId)
    {
        if (invoiceStatusId == Guid.Empty)
            throw new DomainException("El estado de la factura es obligatorio.");

        InvoiceStatusId = invoiceStatusId;
        Touch();
    }

    public void UpdateObservation(string? observation)
    {
        Observation = string.IsNullOrWhiteSpace(observation) ? null : observation.Trim();
        Touch();
    }

    public Money GetBalance(Money totalPaid)
        => TotalAmount.Subtract(totalPaid);

    public void Touch() => UpdatedAt = DateTime.UtcNow;

    private static void ValidateTotals(IEnumerable<InvoiceItem> items)
    {
        if (!items.Any())
            throw new DomainException("La factura debe tener al menos un ítem.");
    }

    private void RecalculateTotal(bool updateTimestamp = true)
    {
        ValidateTotals(_items);
        var sum = _items.Sum(i => i.TotalAmount.Value);
        TotalAmount = Money.EnsureNonNegative(sum);
        if (updateTimestamp)
        {
            Touch();
        }
    }

    private static string GenerateInvoiceCode(string prefix, string invoiceNumber) => $"{prefix}-{invoiceNumber}";

    public static Invoice Restore(Guid invoiceId,
        Guid residentId,
        Guid invoiceStatusId,
        string prefix,
        string invoiceNumber,
        DateOnly issueDate,
        DateOnly dueDate,
        DateOnly cutoffDate,
        Money totalAmount,
        string? observation,
        DateTime createdAt,
        DateTime updatedAt,
        IEnumerable<InvoiceItem> items)
    {
        var invoice = new Invoice(invoiceId, residentId, invoiceStatusId, prefix, invoiceNumber, issueDate, dueDate, cutoffDate, totalAmount, observation, createdAt, updatedAt);
        invoice.SetItems(items, updateTimestamp: false);
        invoice.TotalAmount = totalAmount;
        invoice.UpdatedAt = updatedAt;
        return invoice;
    }
}
