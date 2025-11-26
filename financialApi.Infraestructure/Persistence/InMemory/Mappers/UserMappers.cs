using System.Collections.Generic;
using System.Linq;
using financialApi.Domain.Entities;
using financialApi.Domain.ValueObjects;

namespace financialApi.Infraestructure.Persistence.InMemory.Mappers;

internal static class UserMappers
{
    public static InMemoryDataStore.UserAccountData ToData(UserAccount user) =>
        new(user.UserId, user.Username.Value, user.Email.Value, user.PasswordHash, user.IsActive, user.CreatedAt, user.LastLoginAt);

    public static IEnumerable<InMemoryDataStore.UserRoleData> ToRoleData(UserAccount user) =>
        user.Roles.Select(r => new InMemoryDataStore.UserRoleData(user.UserId, r.RoleId));

    public static UserAccount ToDomain(InMemoryDataStore.UserAccountData data, IEnumerable<Role> roles)
    {
        var username = Username.FromExisting(data.Username);
        var email = EmailAddress.FromExisting(data.Email);
        return UserAccount.Restore(data.UserId, username, email, data.PasswordHash, data.IsActive, data.CreatedAt, data.LastLoginAt, roles);
    }
}
