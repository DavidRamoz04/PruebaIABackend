using System;
using System.Collections.Generic;

namespace financialApi.Application.Models.Requests;

public class RegisterUserRequestDto
{
    public string Username { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public IReadOnlyCollection<string> Roles { get; init; } = Array.Empty<string>();
    public ResidentProfileRequestDto? ResidentProfile { get; init; }
}
