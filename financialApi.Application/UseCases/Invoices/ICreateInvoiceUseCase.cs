using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;

namespace financialApi.Application.UseCases.Invoices;

public interface ICreateInvoiceUseCase
{
    Task<OperationResult<CreateInvoiceResponseDto>> ExecuteAsync(CreateInvoiceRequestDto request, CancellationToken cancellationToken = default);
}
