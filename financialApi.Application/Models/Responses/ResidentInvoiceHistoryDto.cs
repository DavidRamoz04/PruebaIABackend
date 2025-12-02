using System;
using System.Collections.Generic;

namespace financialApi.Application.Models.Responses;

public class ResidentInvoiceHistoryDto
{
    public Guid ResidentId { get; init; }
    public Guid UserId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string? DocumentNumber { get; init; }
    public string ApartmentCode { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public bool IsActive { get; init; }
    public IReadOnlyCollection<InvoiceSummaryDto> Invoices { get; init; } = Array.Empty<InvoiceSummaryDto>();
}
