using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Repositories;
using financialApi.Domain.Entities;
using financialApi.Infraestructure.Persistence.InMemory.Mappers;

namespace financialApi.Infraestructure.Persistence.InMemory.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private readonly InMemoryDataStore _store;

    public InMemoryUserRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public Task<UserAccount?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var userData = _store.Users.FirstOrDefault(u => u.UserId == userId);
        if (userData is null)
        {
            return Task.FromResult<UserAccount?>(null);
        }

        var roleIds = _store.UserRoles
            .Where(ur => ur.UserId == userId)
            .Select(ur => ur.RoleId)
            .ToHashSet();

        var roles = _store.Roles
            .Where(r => roleIds.Contains(r.RoleId))
            .Select(RoleMappers.ToDomain)
            .ToList();

        return Task.FromResult<UserAccount?>(UserMappers.ToDomain(userData, roles));
    }

    public Task<UserAccount?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var userData = _store.Users.FirstOrDefault(u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));
        return userData is null
            ? Task.FromResult<UserAccount?>(null)
            : GetByIdAsync(userData.UserId, cancellationToken);
    }

    public Task<UserAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var userData = _store.Users.FirstOrDefault(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));
        return userData is null
            ? Task.FromResult<UserAccount?>(null)
            : GetByIdAsync(userData.UserId, cancellationToken);
    }

    public Task<IReadOnlyCollection<UserAccount>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = _store.Users
            .Select(userData =>
            {
                var roleIds = _store.UserRoles
                    .Where(ur => ur.UserId == userData.UserId)
                    .Select(ur => ur.RoleId)
                    .ToHashSet();

                var roles = _store.Roles
                    .Where(r => roleIds.Contains(r.RoleId))
                    .Select(RoleMappers.ToDomain)
                    .ToList();

                return UserMappers.ToDomain(userData, roles);
            })
            .ToList();

        return Task.FromResult<IReadOnlyCollection<UserAccount>>(users);
    }

    public Task<IReadOnlyCollection<UserAccount>> GetByIdsAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken = default)
    {
        var idSet = (userIds ?? Array.Empty<Guid>()).ToHashSet();

        var users = _store.Users
            .Where(u => idSet.Contains(u.UserId))
            .Select(userData =>
            {
                var roleIds = _store.UserRoles
                    .Where(ur => ur.UserId == userData.UserId)
                    .Select(ur => ur.RoleId)
                    .ToHashSet();

                var roles = _store.Roles
                    .Where(r => roleIds.Contains(r.RoleId))
                    .Select(RoleMappers.ToDomain)
                    .ToList();

                return UserMappers.ToDomain(userData, roles);
            })
            .ToList();

        return Task.FromResult<IReadOnlyCollection<UserAccount>>(users);
    }

    public Task AddAsync(UserAccount user, CancellationToken cancellationToken = default)
    {
        _store.Users.Add(UserMappers.ToData(user));
        _store.UserRoles.AddRange(UserMappers.ToRoleData(user));
        return Task.CompletedTask;
    }

    public Task UpdateAsync(UserAccount user, CancellationToken cancellationToken = default)
    {
        var existing = _store.Users.FindIndex(u => u.UserId == user.UserId);
        if (existing >= 0)
        {
            _store.Users[existing] = UserMappers.ToData(user);
        }
        else
        {
            _store.Users.Add(UserMappers.ToData(user));
        }

        _store.UserRoles.RemoveAll(ur => ur.UserId == user.UserId);
        _store.UserRoles.AddRange(UserMappers.ToRoleData(user));

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _store.UserRoles.RemoveAll(ur => ur.UserId == userId);
        _store.Users.RemoveAll(u => u.UserId == userId);
        return Task.CompletedTask;
    }
}
