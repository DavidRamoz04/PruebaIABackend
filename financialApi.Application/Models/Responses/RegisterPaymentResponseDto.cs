using System;

namespace financialApi.Application.Models.Responses;

public class RegisterPaymentResponseDto
{
    public Guid PaymentId { get; init; }
    public decimal Balance { get; init; }
    public string InvoiceStatusCode { get; init; } = string.Empty;
}
