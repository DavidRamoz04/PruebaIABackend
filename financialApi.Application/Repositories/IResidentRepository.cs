using System;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Domain.Entities;

namespace financialApi.Application.Repositories;

public interface IResidentRepository
{
    Task<Resident?> GetByIdAsync(Guid residentId, CancellationToken cancellationToken = default);
    Task<Resident?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> ApartmentCodeExistsAsync(string apartmentCode, CancellationToken cancellationToken = default);
    Task<bool> DocumentNumberExistsAsync(string documentNumber, CancellationToken cancellationToken = default);
    Task AddAsync(Resident resident, CancellationToken cancellationToken = default);
}
