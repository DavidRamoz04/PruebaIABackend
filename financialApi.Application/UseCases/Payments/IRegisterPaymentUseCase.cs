using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;

namespace financialApi.Application.UseCases.Payments;

public interface IRegisterPaymentUseCase
{
    Task<OperationResult<RegisterPaymentResponseDto>> ExecuteAsync(RegisterPaymentRequestDto request, CancellationToken cancellationToken = default);
}
