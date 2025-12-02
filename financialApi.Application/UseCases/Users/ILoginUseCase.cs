using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;

namespace financialApi.Application.UseCases.Users;

public interface ILoginUseCase
{
    Task<OperationResult<LoginResponseDto>> ExecuteAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}
