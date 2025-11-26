using System.Collections.Generic;
using System.Linq;
using financialApi.Domain.Entities;

namespace financialApi.Infraestructure.Persistence.InMemory.Mappers;

internal static class RoleMappers
{
    public static InMemoryDataStore.RoleData ToData(Role role) =>
        new(role.RoleId, role.Code, role.Name);

    public static Role ToDomain(InMemoryDataStore.RoleData data) =>
        Role.Restore(data.RoleId, data.Code, data.Name);

    public static IEnumerable<Role> ToDomain(IEnumerable<InMemoryDataStore.RoleData> data)
        => data.Select(ToDomain);
}
