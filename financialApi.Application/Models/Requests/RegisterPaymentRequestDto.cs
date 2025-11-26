using System;

namespace financialApi.Application.Models.Requests;

public class RegisterPaymentRequestDto
{
    public Guid InvoiceId { get; init; }
    public DateOnly PaymentDate { get; init; }
    public decimal Amount { get; init; }
    public bool IsAbono { get; init; }
    public string? PaymentMethodCode { get; init; }
    public string? Reference { get; init; }
}
