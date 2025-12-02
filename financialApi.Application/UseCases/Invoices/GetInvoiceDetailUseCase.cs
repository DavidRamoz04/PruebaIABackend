using System;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Models.Responses;
using financialApi.Application.Repositories;

namespace financialApi.Application.UseCases.Invoices;

public class GetInvoiceDetailUseCase : IGetInvoiceDetailUseCase
{
    private readonly IInvoiceReadRepository _invoiceReadRepository;

    public GetInvoiceDetailUseCase(IInvoiceReadRepository invoiceReadRepository)
    {
        _invoiceReadRepository = invoiceReadRepository;
    }

    public async Task<OperationResult<InvoiceDetailDto>> ExecuteAsync(Guid invoiceId, CancellationToken cancellationToken = default)
    {
        if (invoiceId == Guid.Empty)
        {
            return OperationResult<InvoiceDetailDto>.Failure("El identificador de la factura es obligatorio.");
        }

        var detail = await _invoiceReadRepository.GetInvoiceDetailAsync(invoiceId, cancellationToken);
        if (detail is null)
        {
            return OperationResult<InvoiceDetailDto>.Failure("La factura no existe.");
        }

        return OperationResult<InvoiceDetailDto>.Success(detail);
    }
}
