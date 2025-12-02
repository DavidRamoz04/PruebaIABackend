using System;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Models.Responses;

namespace financialApi.Application.UseCases.Residents;

public interface IResidentQueries
{
    Task<ResidentSummaryDto?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ResidentSummaryDto?> GetByIdAsync(Guid residentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ResidentSummaryDto>> GetAllAsync(CancellationToken cancellationToken = default);
}
