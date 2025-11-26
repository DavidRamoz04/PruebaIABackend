using System;
using financialApi.Domain.Exceptions;

namespace financialApi.Domain.Entities;

public class Payment
{
    private Payment()
    {
        Reference = string.Empty;
    }

    private Payment(Guid paymentId,
        Guid invoiceId,
        DateOnly paymentDate,
        decimal amount,
        bool isAbono,
        Guid? paymentMethodId,
        string? reference,
        Guid? createdByUserId,
        DateTime createdAt)
    {
        PaymentId = paymentId;
        InvoiceId = invoiceId;
        PaymentDate = paymentDate;
        Amount = amount;
        IsAbono = isAbono;
        PaymentMethodId = paymentMethodId;
        Reference = reference ?? string.Empty;
        CreatedByUserId = createdByUserId;
        CreatedAt = createdAt;
    }

    public Guid PaymentId { get; private set; }
    public Guid InvoiceId { get; private set; }
    public DateOnly PaymentDate { get; private set; }
    public decimal Amount { get; private set; }
    public bool IsAbono { get; private set; }
    public Guid? PaymentMethodId { get; private set; }
    public string Reference { get; private set; }
    public Guid? CreatedByUserId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public static Payment Create(Guid invoiceId,
        DateOnly paymentDate,
        decimal amount,
        bool isAbono,
        Guid? paymentMethodId,
        string? reference,
        Guid? createdByUserId,
        DateTime createdAtUtc)
    {
        if (invoiceId == Guid.Empty)
            throw new DomainException("La factura es obligatoria para el pago.");

        if (amount <= 0)
            throw new DomainException("El monto del pago debe ser mayor a cero.");

        return new Payment(Guid.NewGuid(), invoiceId, paymentDate, Math.Round(amount, 2, MidpointRounding.AwayFromZero),
            isAbono, paymentMethodId, string.IsNullOrWhiteSpace(reference) ? null : reference.Trim(), createdByUserId, createdAtUtc);
    }

    public static Payment Restore(Guid paymentId,
        Guid invoiceId,
        DateOnly paymentDate,
        decimal amount,
        bool isAbono,
        Guid? paymentMethodId,
        string? reference,
        Guid? createdByUserId,
        DateTime createdAt)
        => new(paymentId, invoiceId, paymentDate, amount, isAbono, paymentMethodId, reference, createdByUserId, createdAt);
}
