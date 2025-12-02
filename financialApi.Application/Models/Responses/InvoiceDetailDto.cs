using System;
using System.Collections.Generic;

namespace financialApi.Application.Models.Responses;

public class InvoiceDetailDto
{
    public Guid InvoiceId { get; init; }
    public Guid ResidentId { get; init; }
    public string ResidentName { get; init; } = string.Empty;
    public string ResidentEmail { get; init; } = string.Empty;
    public string ApartmentCode { get; init; } = string.Empty;
    public string InvoiceCode { get; init; } = string.Empty;
    public string Prefix { get; init; } = string.Empty;
    public string InvoiceNumber { get; init; } = string.Empty;
    public DateOnly IssueDate { get; init; }
    public DateOnly DueDate { get; init; }
    public DateOnly CutoffDate { get; init; }
    public decimal TotalAmount { get; init; }
    public decimal TotalPaid { get; init; }
    public decimal Balance { get; init; }
    public decimal TotalAbono { get; init; }
    public string InvoiceStatusCode { get; init; } = string.Empty;
    public string InvoiceStatusName { get; init; } = string.Empty;
    public string Observation { get; init; } = string.Empty;
    public string ColorCode { get; init; } = string.Empty;
    public string DisplayStatus { get; init; } = string.Empty;
    public bool IsOverdue { get; init; }
    public bool IsSettled { get; init; }
    public bool IsDueSoon { get; init; }
    public int DaysToDueDate { get; init; }
    public IReadOnlyCollection<InvoiceItemDetailDto> Items { get; init; } = Array.Empty<InvoiceItemDetailDto>();
    public IReadOnlyCollection<InvoicePaymentDetailDto> Payments { get; init; } = Array.Empty<InvoicePaymentDetailDto>();
}

public class InvoiceItemDetailDto
{
    public Guid InvoiceItemId { get; init; }
    public string ChargeTypeCode { get; init; } = string.Empty;
    public string ChargeTypeName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Quantity { get; init; }
    public decimal UnitAmount { get; init; }
    public decimal TotalAmount { get; init; }
}

public class InvoicePaymentDetailDto
{
    public Guid PaymentId { get; init; }
    public DateOnly PaymentDate { get; init; }
    public decimal Amount { get; init; }
    public bool IsAbono { get; init; }
    public string PaymentMethodCode { get; init; } = string.Empty;
    public string PaymentMethodName { get; init; } = string.Empty;
    public string Reference { get; init; } = string.Empty;
    public Guid? CreatedByUserId { get; init; }
}
