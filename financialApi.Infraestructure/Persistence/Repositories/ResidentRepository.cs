using System;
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

public class ResidentRepository : IResidentRepository
{
    private readonly DataBaseContext _context;

    public ResidentRepository(DataBaseContext context)
    {
        _context = context;
    }

    public async Task<Resident?> GetByIdAsync(Guid residentId, CancellationToken cancellationToken = default)
    {
        var resident = await _context.Residents
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.ResidentId == residentId, cancellationToken);

        return resident is null ? null : ToDomain(resident);
    }

    public async Task<Resident?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var resident = await _context.Residents
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.UserId == userId, cancellationToken);

        return resident is null ? null : ToDomain(resident);
    }

    public async Task<bool> ApartmentCodeExistsAsync(string apartmentCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(apartmentCode))
        {
            return false;
        }

        var normalized = apartmentCode.Trim();
        return await _context.Residents
            .AnyAsync(r => EF.Functions.ILike(r.ApartmentCode, normalized), cancellationToken);
    }

    public async Task<bool> DocumentNumberExistsAsync(string documentNumber, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(documentNumber))
        {
            return false;
        }

        var normalized = documentNumber.Trim();
        return await _context.Residents
            .AnyAsync(r => r.DocumentNumber != null && EF.Functions.ILike(r.DocumentNumber, normalized), cancellationToken);
    }

    public async Task AddAsync(Resident resident, CancellationToken cancellationToken = default)
    {
        var data = ToData(resident);
        await _context.Residents.AddAsync(data, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static Resident ToDomain(ResidentData data)
    {
        var apartmentCode = ApartmentCode.FromExisting(data.ApartmentCode);
        return Resident.Restore(
            data.ResidentId,
            data.UserId,
            data.FullName,
            data.DocumentNumber,
            apartmentCode,
            data.Phone,
            data.IsActive);
    }

    private static ResidentData ToData(Resident resident)
        => new()
        {
            ResidentId = resident.ResidentId,
            UserId = resident.UserId,
            FullName = resident.FullName,
            DocumentNumber = resident.DocumentNumber,
            ApartmentCode = resident.ApartmentCode,
            Phone = resident.Phone,
            IsActive = resident.IsActive
        };
}
