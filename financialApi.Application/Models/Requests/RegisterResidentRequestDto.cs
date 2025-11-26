using System;

namespace financialApi.Application.Models.Requests;

public class RegisterResidentRequestDto
{
    public Guid UserId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string? DocumentNumber { get; init; }
    public string ApartmentCode { get; init; } = string.Empty;
    public string? Phone { get; init; }
}
