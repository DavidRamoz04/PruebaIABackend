using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;
using financialApi.Application.Repositories;

namespace financialApi.Application.UseCases.Invoices;

public class GetInvoiceSummaryUseCase : IGetInvoiceSummaryUseCase
{
    private readonly IInvoiceReadRepository _invoiceReadRepository;

    public GetInvoiceSummaryUseCase(IInvoiceReadRepository invoiceReadRepository)
    {
        _invoiceReadRepository = invoiceReadRepository;
    }

    public async Task<OperationResult<IReadOnlyCollection<InvoiceSummaryDto>>> ExecuteAsync(InvoiceSummaryFilterDto filter, CancellationToken cancellationToken = default)
    {
        if (filter is null)
        {
            return OperationResult<IReadOnlyCollection<InvoiceSummaryDto>>.Failure("El filtro es obligatorio.");
        }

        var summaries = await _invoiceReadRepository.GetInvoiceSummariesAsync(filter, cancellationToken);
        return OperationResult<IReadOnlyCollection<InvoiceSummaryDto>>.Success(summaries);
    }
}
