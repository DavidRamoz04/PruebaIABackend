using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Repositories;
using financialApi.Domain.Entities;
using financialApi.Infraestructure.Persistence.InMemory.Mappers;

namespace financialApi.Infraestructure.Persistence.InMemory.Repositories;

public class InMemoryChargeTypeRepository : IChargeTypeRepository
{
    private readonly InMemoryDataStore _store;

    public InMemoryChargeTypeRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public Task<IReadOnlyCollection<ChargeType>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = _store.ChargeTypes.Select(ChargeTypeMappers.ToDomain).ToList();
        return Task.FromResult<IReadOnlyCollection<ChargeType>>(result);
    }

    public Task<ChargeType?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var chargeType = _store.ChargeTypes.FirstOrDefault(c => c.Code.Equals(code, System.StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(chargeType is null ? null : ChargeTypeMappers.ToDomain(chargeType));
    }
}
