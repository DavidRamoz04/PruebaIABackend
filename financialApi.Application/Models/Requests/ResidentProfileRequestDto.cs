using System;

namespace financialApi.Application.Models.Requests;

public class ResidentProfileRequestDto
{
    public string FullName { get; init; } = string.Empty;
    public string ApartmentCode { get; init; } = string.Empty;
    public string? DocumentNumber { get; init; }
    public string? Phone { get; init; }
}
