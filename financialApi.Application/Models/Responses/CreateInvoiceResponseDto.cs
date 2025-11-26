using System;

namespace financialApi.Application.Models.Responses;

public class CreateInvoiceResponseDto
{
    public Guid InvoiceId { get; init; }
    public string InvoiceCode { get; init; } = string.Empty;
    public decimal TotalAmount { get; init; }
}
