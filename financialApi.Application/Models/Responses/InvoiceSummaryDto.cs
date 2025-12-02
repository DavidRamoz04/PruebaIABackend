using System;

namespace financialApi.Application.Models.Responses;

public class InvoiceSummaryDto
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
    public string DisplayStatus { get; init; } = string.Empty;
    public string ColorCode { get; init; } = string.Empty;
    public bool IsOverdue { get; init; }
    public bool IsSettled { get; init; }
    public bool IsDueSoon { get; init; }
    public int DaysToDueDate { get; init; }
    public string Observation { get; init; } = string.Empty;
}
