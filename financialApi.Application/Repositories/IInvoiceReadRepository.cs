using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Models.Responses;
using financialApi.Application.Models.Requests;

namespace financialApi.Application.Repositories;

public interface IInvoiceReadRepository
{
    Task<IReadOnlyCollection<InvoiceSummaryDto>> GetInvoiceSummariesAsync(InvoiceSummaryFilterDto filter, CancellationToken cancellationToken = default);
}
