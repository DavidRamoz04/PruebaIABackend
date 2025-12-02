using System;
using System.Collections.Generic;

namespace financialApi.Infraestructure.Persistence.Entities;

public class RoleData
{
    public Guid RoleId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public ICollection<UserRoleData> UserRoles { get; set; } = new List<UserRoleData>();
}
