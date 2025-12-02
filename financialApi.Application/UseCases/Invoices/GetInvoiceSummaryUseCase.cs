using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;
using financialApi.Application.Repositories;

namespace financialApi.Application.UseCases.Invoices;

public class GetResidentInvoiceSummariesUseCase : IGetResidentInvoiceSummariesUseCase
{
    private readonly IInvoiceReadRepository _invoiceReadRepository;

    public GetResidentInvoiceSummariesUseCase(IInvoiceReadRepository invoiceReadRepository)
    {
        _invoiceReadRepository = invoiceReadRepository;
    }

    public async Task<OperationResult<IReadOnlyCollection<InvoiceSummaryDto>>> ExecuteAsync(Guid residentId, InvoiceSummaryFilterDto filter, CancellationToken cancellationToken = default)
    {
        if (residentId == Guid.Empty)
        {
            return OperationResult<IReadOnlyCollection<InvoiceSummaryDto>>.Failure("El identificador del residente es obligatorio.");
        }

        if (filter is null)
        {
            return OperationResult<IReadOnlyCollection<InvoiceSummaryDto>>.Failure("El filtro es obligatorio.");
        }

        var summaries = await _invoiceReadRepository.GetResidentInvoicesAsync(residentId, filter, cancellationToken);
        return OperationResult<IReadOnlyCollection<InvoiceSummaryDto>>.Success(summaries);
    }
}
