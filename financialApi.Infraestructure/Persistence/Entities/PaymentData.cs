using System;

namespace financialApi.Infraestructure.Persistence.Entities;

public class PaymentData
{
    public Guid PaymentId { get; set; }
    public Guid InvoiceId { get; set; }
    public DateOnly PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public bool IsAbono { get; set; }
    public Guid? PaymentMethodId { get; set; }
    public string? Reference { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }

    public InvoiceData Invoice { get; set; } = null!;
    public PaymentMethodData? PaymentMethod { get; set; }
    public UserAccountData? CreatedByUser { get; set; }
}
