using System;

namespace financialApi.Application.Models.Responses;

public class LoginResponseDto
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string[] Roles { get; set; } = Array.Empty<string>();
    public bool IsActive { get; set; }
    public DateTime? LastLoginAt { get; set; }
}
