using System;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;
using financialApi.Application.Repositories;

namespace financialApi.Application.UseCases.Residents;

public class GetResidentInvoiceHistoryUseCase : IGetResidentInvoiceHistoryUseCase
{
    private readonly IResidentRepository _residentRepository;
    private readonly IInvoiceReadRepository _invoiceReadRepository;

    public GetResidentInvoiceHistoryUseCase(
        IResidentRepository residentRepository,
        IInvoiceReadRepository invoiceReadRepository)
    {
        _residentRepository = residentRepository;
        _invoiceReadRepository = invoiceReadRepository;
    }

    public async Task<OperationResult<ResidentInvoiceHistoryDto>> ExecuteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
        {
            return OperationResult<ResidentInvoiceHistoryDto>.Failure("El identificador de usuario es obligatorio.");
        }

        var resident = await _residentRepository.GetByUserIdAsync(userId, cancellationToken);
        if (resident is null)
        {
            return OperationResult<ResidentInvoiceHistoryDto>.Failure("No se encontró un residente asociado al usuario.");
        }

        var invoices = await _invoiceReadRepository.GetResidentInvoicesAsync(
            resident.ResidentId,
            new InvoiceSummaryFilterDto
            {
                ResidentId = resident.ResidentId,
                SortDescending = true
            },
            cancellationToken);

        var response = new ResidentInvoiceHistoryDto
        {
            ResidentId = resident.ResidentId,
            UserId = resident.UserId,
            FullName = resident.FullName,
            DocumentNumber = resident.DocumentNumber,
            ApartmentCode = resident.ApartmentCode.Value,
            Phone = resident.Phone,
            IsActive = resident.IsActive,
            Invoices = invoices
        };

        return OperationResult<ResidentInvoiceHistoryDto>.Success(response);
    }
}
