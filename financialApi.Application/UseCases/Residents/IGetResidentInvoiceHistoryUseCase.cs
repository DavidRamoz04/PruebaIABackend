using System;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Models.Responses;

namespace financialApi.Application.UseCases.Residents;

public interface IGetResidentInvoiceHistoryUseCase
{
    Task<OperationResult<ResidentInvoiceHistoryDto>> ExecuteAsync(Guid userId, CancellationToken cancellationToken = default);
}
