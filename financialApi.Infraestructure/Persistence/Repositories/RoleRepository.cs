using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Repositories;
using financialApi.Domain.Entities;
using financialApi.Infraestructure.Persistence.Context;
using financialApi.Infraestructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace financialApi.Infraestructure.Persistence.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly DataBaseContext _context;

    public RoleRepository(DataBaseContext context)
    {
        _context = context;
    }

    public async Task<Role?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return null;
        }

        var normalized = code.Trim().ToUpperInvariant();

        var role = await _context.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Code.ToUpper() == normalized, cancellationToken);

        return role is null ? null : ToDomain(role);
    }

    public async Task<IReadOnlyCollection<Role>> GetByCodesAsync(IEnumerable<string> codes, CancellationToken cancellationToken = default)
    {
        var normalizedCodes = (codes ?? Array.Empty<string>())
            .Select(c => c.Trim().ToUpperInvariant())
            .Distinct()
            .ToArray();

        if (normalizedCodes.Length == 0)
        {
            return Array.Empty<Role>();
        }

        var roles = await _context.Roles
            .AsNoTracking()
            .Where(r => normalizedCodes.Contains(r.Code.ToUpper()))
            .OrderBy(r => r.Code)
            .ToListAsync(cancellationToken);

        return roles.Select(ToDomain).ToList();
    }

    private static Role ToDomain(RoleData data)
        => Role.Restore(data.RoleId, data.Code, data.Name);
}
