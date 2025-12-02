using System;

namespace financialApi.Infraestructure.Persistence.Entities;

public class UserRoleData
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }

    public UserAccountData User { get; set; } = null!;
    public RoleData Role { get; set; } = null!;
}
