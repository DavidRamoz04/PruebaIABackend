using System;

namespace financialApi.Application.Models.Responses;

public class ResidentSummaryDto
{
    public Guid ResidentId { get; init; }
    public Guid UserId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string? DocumentNumber { get; init; }
    public string ApartmentCode { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public bool IsActive { get; init; }
}
