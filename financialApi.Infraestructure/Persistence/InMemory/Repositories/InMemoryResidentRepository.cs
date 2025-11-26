using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Repositories;
using financialApi.Domain.Entities;
using financialApi.Infraestructure.Persistence.InMemory.Mappers;

namespace financialApi.Infraestructure.Persistence.InMemory.Repositories;

public class InMemoryResidentRepository : IResidentRepository
{
    private readonly InMemoryDataStore _store;

    public InMemoryResidentRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public Task<Resident?> GetByIdAsync(Guid residentId, CancellationToken cancellationToken = default)
    {
        var resident = _store.Residents.FirstOrDefault(r => r.ResidentId == residentId);
        return Task.FromResult(resident is null ? null : ResidentMappers.ToDomain(resident));
    }

    public Task<Resident?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var resident = _store.Residents.FirstOrDefault(r => r.UserId == userId);
        return Task.FromResult(resident is null ? null : ResidentMappers.ToDomain(resident));
    }

    public Task<bool> ApartmentCodeExistsAsync(string apartmentCode, CancellationToken cancellationToken = default)
    {
        var exists = _store.Residents.Any(r => string.Equals(r.ApartmentCode, apartmentCode, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(exists);
    }

    public Task<bool> DocumentNumberExistsAsync(string documentNumber, CancellationToken cancellationToken = default)
    {
        var exists = _store.Residents.Any(r => string.Equals(r.DocumentNumber, documentNumber, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(exists);
    }

    public Task AddAsync(Resident resident, CancellationToken cancellationToken = default)
    {
        _store.Residents.Add(ResidentMappers.ToData(resident));
        return Task.CompletedTask;
    }
}
