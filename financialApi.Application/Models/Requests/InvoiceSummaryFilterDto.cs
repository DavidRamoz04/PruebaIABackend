using System;
using System.Collections.Generic;

namespace financialApi.Application.Models.Requests;

public class InvoiceSummaryFilterDto
{
    public Guid? ResidentId { get; init; }
    public IReadOnlyCollection<string> StatusCodes { get; init; } = Array.Empty<string>();
    public DateOnly? FromIssueDate { get; init; }
    public DateOnly? ToIssueDate { get; init; }
    public string? InvoiceNumber { get; init; }
    public bool SortDescending { get; init; } = true;
}
