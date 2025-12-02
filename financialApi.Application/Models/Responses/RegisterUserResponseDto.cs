using System;
using System.Collections.Generic;

namespace financialApi.Application.Models.Responses;

public class RegisterUserResponseDto
{
    public Guid UserId { get; init; }
    public string Username { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public IReadOnlyCollection<string> Roles { get; init; } = Array.Empty<string>();
    public Guid? ResidentId { get; init; }
    public string? ResidentApartmentCode { get; init; }
}
