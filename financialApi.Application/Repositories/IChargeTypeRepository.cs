using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Domain.Entities;

namespace financialApi.Application.Repositories;

public interface IChargeTypeRepository
{
    Task<IReadOnlyCollection<ChargeType>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ChargeType?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
}
