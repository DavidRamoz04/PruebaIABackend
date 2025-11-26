using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Domain.Entities;

namespace financialApi.Application.Repositories;

public interface IInvoiceStatusRepository
{
    Task<IReadOnlyCollection<InvoiceStatus>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<InvoiceStatus?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<InvoiceStatus?> GetByIdAsync(Guid invoiceStatusId, CancellationToken cancellationToken = default);
}
