using System;
using System.Collections.Generic;

namespace financialApi.Application.Models.Requests;

public class CreateInvoiceRequestDto
{
    public Guid ResidentId { get; init; }
    public string? Prefix { get; init; }
    public string? InvoiceNumber { get; init; }
    public DateOnly IssueDate { get; init; }
    public DateOnly DueDate { get; init; }
    public DateOnly CutoffDate { get; init; }
    public string? Observation { get; init; }
    public IReadOnlyCollection<CreateInvoiceItemRequestDto> Items { get; init; } = Array.Empty<CreateInvoiceItemRequestDto>();
}

public class CreateInvoiceItemRequestDto
{
    public string ChargeTypeCode { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Quantity { get; init; }
    public decimal UnitAmount { get; init; }
}
