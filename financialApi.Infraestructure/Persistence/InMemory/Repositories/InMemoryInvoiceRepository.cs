using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Repositories;
using financialApi.Domain.Entities;
using financialApi.Infraestructure.Persistence.InMemory.Mappers;

namespace financialApi.Infraestructure.Persistence.InMemory.Repositories;

public class InMemoryInvoiceRepository : IInvoiceRepository
{
    private readonly InMemoryDataStore _store;

    public InMemoryInvoiceRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public Task<Invoice?> GetByIdAsync(Guid invoiceId, CancellationToken cancellationToken = default)
    {
        var invoiceData = _store.Invoices.FirstOrDefault(i => i.InvoiceId == invoiceId);
        if (invoiceData is null)
        {
            return Task.FromResult<Invoice?>(null);
        }

        var items = _store.InvoiceItems
            .Where(ii => ii.InvoiceId == invoiceId)
            .Select(InvoiceMappers.ToDomain)
            .ToList();

        return Task.FromResult<Invoice?>(InvoiceMappers.ToDomain(invoiceData, items));
    }

    public Task<bool> ExistsByPrefixAndNumberAsync(string prefix, string invoiceNumber, CancellationToken cancellationToken = default)
    {
        var exists = _store.Invoices.Any(i => string.Equals(i.Prefix, prefix, StringComparison.OrdinalIgnoreCase)
                                              && string.Equals(i.InvoiceNumber, invoiceNumber, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(exists);
    }

    public Task AddAsync(Invoice invoice, CancellationToken cancellationToken = default)
    {
        _store.Invoices.Add(InvoiceMappers.ToData(invoice));
        _store.InvoiceItems.AddRange(InvoiceMappers.ToItemData(invoice));
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Invoice invoice, CancellationToken cancellationToken = default)
    {
        var index = _store.Invoices.FindIndex(i => i.InvoiceId == invoice.InvoiceId);
        if (index >= 0)
        {
            _store.Invoices[index] = InvoiceMappers.ToData(invoice);
        }
        else
        {
            _store.Invoices.Add(InvoiceMappers.ToData(invoice));
        }

        _store.InvoiceItems.RemoveAll(ii => ii.InvoiceId == invoice.InvoiceId);
        _store.InvoiceItems.AddRange(InvoiceMappers.ToItemData(invoice));

        return Task.CompletedTask;
    }
}
