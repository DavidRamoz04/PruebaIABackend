using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;

namespace financialApi.Application.Repositories;

public interface IInvoiceReadRepository
{
    Task<IReadOnlyCollection<InvoiceSummaryDto>> GetResidentInvoicesAsync(Guid residentId, InvoiceSummaryFilterDto filter, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<InvoiceSummaryDto>> GetAdminInvoicesAsync(InvoiceSummaryFilterDto filter, CancellationToken cancellationToken = default);
    Task<InvoiceDetailDto?> GetInvoiceDetailAsync(Guid invoiceId, CancellationToken cancellationToken = default);
}
