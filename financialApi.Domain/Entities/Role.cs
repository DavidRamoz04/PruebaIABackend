using System;

namespace financialApi.Domain.Entities;

public class Role
{
    private Role()
    {
        Code = string.Empty;
        Name = string.Empty;
    }

    private Role(Guid roleId, string code, string name)
    {
        RoleId = roleId;
        Code = code;
        Name = name;
    }

    public Guid RoleId { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }

    public static Role Create(string code, string name)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new InvalidOperationException("El código del rol es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException("El nombre del rol es obligatorio.");
        }

        return new Role(Guid.NewGuid(), code.Trim().ToUpperInvariant(), name.Trim());
    }

    public static Role Restore(Guid roleId, string code, string name)
        => new(roleId, code, name);
}
