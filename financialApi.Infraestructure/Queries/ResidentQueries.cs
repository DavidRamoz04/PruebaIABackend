using System;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Models.Responses;
using financialApi.Application.UseCases.Residents;
using financialApi.Infraestructure.Persistence.Context;
using financialApi.Infraestructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace financialApi.Infraestructure.Queries;

public class ResidentQueries : IResidentQueries
{
    private readonly DataBaseContext _context;

    public ResidentQueries(DataBaseContext context)
    {
        _context = context;
    }

    public async Task<ResidentSummaryDto?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var resident = await _context.Residents
            .AsNoTracking()
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.UserId == userId, cancellationToken);

        return resident is null ? null : Map(resident);
    }

    public async Task<ResidentSummaryDto?> GetByIdAsync(Guid residentId, CancellationToken cancellationToken = default)
    {
        var resident = await _context.Residents
            .AsNoTracking()
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.ResidentId == residentId, cancellationToken);

        return resident is null ? null : Map(resident);
    }

    public async Task<IReadOnlyCollection<ResidentSummaryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var residents = await _context.Residents
            .AsNoTracking()
            .Include(r => r.User)
            .OrderBy(r => r.FullName)
            .ToListAsync(cancellationToken);

        return residents
            .Select(Map)
            .ToList();
    }

    private static ResidentSummaryDto Map(ResidentData data)
        => new()
        {
            ResidentId = data.ResidentId,
            UserId = data.UserId,
            FullName = data.FullName,
            DocumentNumber = data.DocumentNumber,
            ApartmentCode = data.ApartmentCode,
            Phone = data.Phone,
            IsActive = data.IsActive
        };
}
