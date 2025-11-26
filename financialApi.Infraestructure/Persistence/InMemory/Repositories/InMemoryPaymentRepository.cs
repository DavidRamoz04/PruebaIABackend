using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Repositories;
using financialApi.Domain.Entities;
using financialApi.Infraestructure.Persistence.InMemory.Mappers;

namespace financialApi.Infraestructure.Persistence.InMemory.Repositories;

public class InMemoryPaymentRepository : IPaymentRepository
{
    private readonly InMemoryDataStore _store;

    public InMemoryPaymentRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public Task AddAsync(Payment payment, CancellationToken cancellationToken = default)
    {
        _store.Payments.Add(PaymentMappers.ToData(payment));
        return Task.CompletedTask;
    }

    public Task<decimal> GetTotalPaidAsync(Guid invoiceId, CancellationToken cancellationToken = default)
    {
        var total = _store.Payments
            .Where(p => p.InvoiceId == invoiceId)
            .Sum(p => p.Amount);

        return Task.FromResult(total);
    }
}
