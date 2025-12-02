using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Repositories;
using financialApi.Domain.Entities;
using financialApi.Infraestructure.Persistence.InMemory.Mappers;

namespace financialApi.Infraestructure.Persistence.InMemory.Repositories;

public class InMemoryInvoiceStatusRepository : IInvoiceStatusRepository
{
    private readonly InMemoryDataStore _store;

    public InMemoryInvoiceStatusRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public Task<IReadOnlyCollection<InvoiceStatus>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = _store.InvoiceStatuses.Select(InvoiceStatusMappers.ToDomain).ToList();
        return Task.FromResult<IReadOnlyCollection<InvoiceStatus>>(result);
    }

    public Task<InvoiceStatus?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var status = _store.InvoiceStatuses.FirstOrDefault(s => s.Code.Equals(code, System.StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(status is null ? null : InvoiceStatusMappers.ToDomain(status));
    }

    public Task<InvoiceStatus?> GetByIdAsync(Guid invoiceStatusId, CancellationToken cancellationToken = default)
    {
        var status = _store.InvoiceStatuses.FirstOrDefault(s => s.InvoiceStatusId == invoiceStatusId);
        return Task.FromResult(status is null ? null : InvoiceStatusMappers.ToDomain(status));
    }
}
