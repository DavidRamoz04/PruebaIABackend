using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Repositories;
using financialApi.Domain.Entities;
using financialApi.Infraestructure.Persistence.InMemory.Mappers;

namespace financialApi.Infraestructure.Persistence.InMemory.Repositories;

public class InMemoryRoleRepository : IRoleRepository
{
    private readonly InMemoryDataStore _store;

    public InMemoryRoleRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public Task<Role?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var role = _store.Roles.FirstOrDefault(r => string.Equals(r.Code, code, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(role is null ? null : RoleMappers.ToDomain(role));
    }

    public Task<IReadOnlyCollection<Role>> GetByCodesAsync(IEnumerable<string> codes, CancellationToken cancellationToken = default)
    {
        var codeSet = codes.Select(c => c.ToUpperInvariant()).ToHashSet();
        var roles = _store.Roles
            .Where(r => codeSet.Contains(r.Code.ToUpperInvariant()))
            .Select(RoleMappers.ToDomain)
            .ToList();

        return Task.FromResult<IReadOnlyCollection<Role>>(roles);
    }
}
