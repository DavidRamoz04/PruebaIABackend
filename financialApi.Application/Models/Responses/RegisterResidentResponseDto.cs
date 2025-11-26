using System;

namespace financialApi.Application.Models.Responses;

public class RegisterResidentResponseDto
{
    public Guid ResidentId { get; init; }
    public Guid UserId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string ApartmentCode { get; init; } = string.Empty;
}
