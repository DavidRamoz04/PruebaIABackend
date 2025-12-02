using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Models.Responses;

namespace financialApi.Application.UseCases.Users;

public interface IGetAllUsersUseCase
{
    Task<OperationResult<IReadOnlyCollection<UserSummaryDto>>> ExecuteAsync(CancellationToken cancellationToken = default);
}
