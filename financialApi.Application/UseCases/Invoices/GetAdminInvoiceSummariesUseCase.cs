using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;
using financialApi.Application.Repositories;

namespace financialApi.Application.UseCases.Invoices;

public class GetAdminInvoiceSummariesUseCase : IGetAdminInvoiceSummariesUseCase
{
    private readonly IInvoiceReadRepository _invoiceReadRepository;

    public GetAdminInvoiceSummariesUseCase(IInvoiceReadRepository invoiceReadRepository)
    {
        _invoiceReadRepository = invoiceReadRepository;
    }

    public async Task<OperationResult<IReadOnlyCollection<InvoiceSummaryDto>>> ExecuteAsync(InvoiceSummaryFilterDto filter, CancellationToken cancellationToken = default)
    {
        if (filter is null)
        {
            return OperationResult<IReadOnlyCollection<InvoiceSummaryDto>>.Failure("El filtro es obligatorio.");
        }

        var summaries = await _invoiceReadRepository.GetAdminInvoicesAsync(filter, cancellationToken);
        return OperationResult<IReadOnlyCollection<InvoiceSummaryDto>>.Success(summaries);
    }
}
