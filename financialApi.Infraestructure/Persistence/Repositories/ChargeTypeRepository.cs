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

public class ChargeTypeRepository : IChargeTypeRepository
{
    private readonly DataBaseContext _context;

    public ChargeTypeRepository(DataBaseContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<ChargeType>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var chargeTypes = await _context.ChargeTypes
            .AsNoTracking()
            .OrderBy(ct => ct.Name)
            .ToListAsync(cancellationToken);

        return chargeTypes.Select(ToDomain).ToList();
    }

    public async Task<ChargeType?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return null;
        }

        var normalized = code.Trim().ToUpperInvariant();

        var chargeType = await _context.ChargeTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(ct => ct.Code.ToUpper() == normalized, cancellationToken);

        return chargeType is null ? null : ToDomain(chargeType);
    }

    private static ChargeType ToDomain(ChargeTypeData data)
        => ChargeType.Restore(data.ChargeTypeId, data.Code, data.Name, data.Description ?? string.Empty);
}
