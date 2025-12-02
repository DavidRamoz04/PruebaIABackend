using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;

namespace financialApi.Application.UseCases.Invoices;

public interface IGetResidentInvoiceSummariesUseCase
{
    Task<OperationResult<IReadOnlyCollection<InvoiceSummaryDto>>> ExecuteAsync(Guid residentId, InvoiceSummaryFilterDto filter, CancellationToken cancellationToken = default);
}

public interface IGetAdminInvoiceSummariesUseCase
{
    Task<OperationResult<IReadOnlyCollection<InvoiceSummaryDto>>> ExecuteAsync(InvoiceSummaryFilterDto filter, CancellationToken cancellationToken = default);
}

public interface IGetInvoiceDetailUseCase
{
    Task<OperationResult<InvoiceDetailDto>> ExecuteAsync(Guid invoiceId, CancellationToken cancellationToken = default);
}
