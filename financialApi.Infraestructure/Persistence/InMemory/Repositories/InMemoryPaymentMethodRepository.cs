using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Repositories;
using financialApi.Domain.Entities;
using financialApi.Infraestructure.Persistence.InMemory.Mappers;

namespace financialApi.Infraestructure.Persistence.InMemory.Repositories;

public class InMemoryPaymentMethodRepository : IPaymentMethodRepository
{
    private readonly InMemoryDataStore _store;

    public InMemoryPaymentMethodRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public Task<PaymentMethod?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var method = _store.PaymentMethods.FirstOrDefault(m => string.Equals(m.Code, code, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(method is null ? null : PaymentMethodMappers.ToDomain(method));
    }
}
