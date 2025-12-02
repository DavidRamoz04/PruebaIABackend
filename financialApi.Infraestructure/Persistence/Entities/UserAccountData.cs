using System;
using System.Collections.Generic;

namespace financialApi.Infraestructure.Persistence.Entities;

public class UserAccountData
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }

    public ICollection<UserRoleData> UserRoles { get; set; } = new List<UserRoleData>();
    public ICollection<PaymentData> PaymentsCreated { get; set; } = new List<PaymentData>();
    public ResidentData? Resident { get; set; }
}
