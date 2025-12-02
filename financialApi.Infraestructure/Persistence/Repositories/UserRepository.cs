using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Repositories;
using financialApi.Domain.Entities;
using financialApi.Domain.ValueObjects;
using financialApi.Infraestructure.Persistence.Context;
using financialApi.Infraestructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace financialApi.Infraestructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DataBaseContext _context;

    public UserRepository(DataBaseContext context)
    {
        _context = context;
    }

    public async Task<UserAccount?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var userData = await QueryWithRoles()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);

        return userData is null ? null : ToDomain(userData);
    }

    public async Task<UserAccount?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return null;
        }

        var normalized = username.Trim().ToUpperInvariant();

        var userData = await QueryWithRoles()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username.ToUpper() == normalized, cancellationToken);

        return userData is null ? null : ToDomain(userData);
    }

    public async Task<UserAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        var normalized = email.Trim().ToLowerInvariant();

        var userData = await QueryWithRoles()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalized, cancellationToken);

        return userData is null ? null : ToDomain(userData);
    }

    public async Task<IReadOnlyCollection<UserAccount>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await QueryWithRoles()
            .AsNoTracking()
            .OrderBy(u => u.Username)
            .ToListAsync(cancellationToken);

        return users.Select(ToDomain).ToList();
    }

    public async Task<IReadOnlyCollection<UserAccount>> GetByIdsAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken = default)
    {
        var ids = (userIds ?? Array.Empty<Guid>()).ToArray();
        if (ids.Length == 0)
        {
            return Array.Empty<UserAccount>();
        }

        var users = await QueryWithRoles()
            .AsNoTracking()
            .Where(u => ids.Contains(u.UserId))
            .ToListAsync(cancellationToken);

        return users.Select(ToDomain).ToList();
    }

    public async Task AddAsync(UserAccount user, CancellationToken cancellationToken = default)
    {
        var userData = ToData(user);
        await _context.UserAccounts.AddAsync(userData, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(UserAccount user, CancellationToken cancellationToken = default)
    {
        var existing = await QueryWithRoles()
            .FirstOrDefaultAsync(u => u.UserId == user.UserId, cancellationToken);

        if (existing is null)
        {
            await AddAsync(user, cancellationToken);
            return;
        }

        existing.Username = user.Username;
        existing.Email = user.Email;
        existing.PasswordHash = user.PasswordHash;
        existing.IsActive = user.IsActive;
        existing.CreatedAt = user.CreatedAt;
        existing.LastLoginAt = user.LastLoginAt;

        _context.UserRoles.RemoveRange(existing.UserRoles);
        existing.UserRoles.Clear();

        foreach (var role in user.Roles)
        {
            existing.UserRoles.Add(new UserRoleData
            {
                UserId = user.UserId,
                RoleId = role.RoleId
            });
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var existing = await _context.UserAccounts
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);

        if (existing is null)
        {
            return;
        }

        _context.UserRoles.RemoveRange(existing.UserRoles);
        _context.UserAccounts.Remove(existing);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<UserAccountData> QueryWithRoles()
        => _context.UserAccounts
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role);

    private static UserAccount ToDomain(UserAccountData data)
    {
        var username = Username.FromExisting(data.Username);
        var email = EmailAddress.FromExisting(data.Email);

        var roles = data.UserRoles
            .Where(ur => ur.Role is not null)
            .Select(ur => Role.Restore(ur.Role.RoleId, ur.Role.Code, ur.Role.Name))
            .ToList();

        return UserAccount.Restore(
            data.UserId,
            username,
            email,
            data.PasswordHash,
            data.IsActive,
            data.CreatedAt,
            data.LastLoginAt,
            roles);
    }

    private static UserAccountData ToData(UserAccount user)
    {
        var data = new UserAccountData
        {
            UserId = user.UserId,
            Username = user.Username,
            Email = user.Email,
            PasswordHash = user.PasswordHash,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt,
        };

        foreach (var role in user.Roles)
        {
            data.UserRoles.Add(new UserRoleData
            {
                UserId = user.UserId,
                RoleId = role.RoleId
            });
        }

        return data;
    }
}
