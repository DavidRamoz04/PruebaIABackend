using System;
using System.Collections.Generic;
using System.Linq;
using financialApi.Domain.Exceptions;
using financialApi.Domain.ValueObjects;

namespace financialApi.Domain.Entities;

public class UserAccount
{
    private readonly List<Role> _roles = new();

    private UserAccount()
    {
        Username = Username.Empty;
        Email = EmailAddress.Empty;
        PasswordHash = string.Empty;
    }

    private UserAccount(Guid userId, Username username, EmailAddress email, string passwordHash, bool isActive, DateTime createdAt, DateTime? lastLoginAt = null)
    {
        UserId = userId;
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
        IsActive = isActive;
        CreatedAt = createdAt;
        LastLoginAt = lastLoginAt;
    }

    public Guid UserId { get; private set; }
    public Username Username { get; private set; }
    public EmailAddress Email { get; private set; }
    public string PasswordHash { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    public IReadOnlyCollection<Role> Roles => _roles.AsReadOnly();

    public static UserAccount Create(string username, string email, string passwordHash, DateTime createdAtUtc)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("El hash de la contraseña es obligatorio.");

        var usernameVo = ValueObjects.Username.Create(username);
        var emailVo = EmailAddress.Create(email);

        return new UserAccount(Guid.NewGuid(), usernameVo, emailVo, passwordHash, true, createdAtUtc);
    }

    public static UserAccount Restore(Guid userId, Username username, EmailAddress email, string passwordHash, bool isActive, DateTime createdAt, DateTime? lastLoginAt, IEnumerable<Role> roles)
    {
        var user = new UserAccount(userId, username, email, passwordHash, isActive, createdAt, lastLoginAt);
        user.SetRoles(roles);
        return user;
    }

    public void SetPasswordHash(string passwordHash)
    {
        PasswordHash = string.IsNullOrWhiteSpace(passwordHash)
            ? throw new DomainException("El hash de la contraseña es obligatorio.")
            : passwordHash;
    }

    public void AssignRole(Role role)
    {
        if (_roles.Any(r => r.RoleId == role.RoleId))
            return;

        _roles.Add(role);
    }

    public void SetRoles(IEnumerable<Role> roles)
    {
        _roles.Clear();
        _roles.AddRange(roles);
    }

    public void RemoveRole(Guid roleId)
    {
        _roles.RemoveAll(r => r.RoleId == roleId);
    }

    public void Deactivate() => IsActive = false;

    public void Activate() => IsActive = true;

    public void UpdateLastLogin(DateTime loginAtUtc) => LastLoginAt = loginAtUtc;
}
