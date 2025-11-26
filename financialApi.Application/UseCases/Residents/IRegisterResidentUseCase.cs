using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;

namespace financialApi.Application.UseCases.Residents;

public interface IRegisterResidentUseCase
{
    Task<OperationResult<RegisterResidentResponseDto>> ExecuteAsync(RegisterResidentRequestDto request, CancellationToken cancellationToken = default);
}
