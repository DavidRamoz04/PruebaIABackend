using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Constants;
using financialApi.Application.Models.Responses;
using financialApi.Application.Repositories;
using financialApi.Application.Services;

namespace financialApi.Application.UseCases.Users;

public class GetAllUsersUseCase : IGetAllUsersUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetAllUsersUseCase(
        IUserRepository userRepository,
        ICurrentUserService currentUserService)
    {
        _userRepository = userRepository;
        _currentUserService = currentUserService;
    }

    public async Task<OperationResult<IReadOnlyCollection<UserSummaryDto>>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var currentUserId = _currentUserService.GetCurrentUserId();
        if (currentUserId is null)
        {
            return OperationResult<IReadOnlyCollection<UserSummaryDto>>.Failure("El usuario actual no está autenticado.");
        }

        var currentUser = await _userRepository.GetByIdAsync(currentUserId.Value, cancellationToken);
        if (currentUser is null)
        {
            return OperationResult<IReadOnlyCollection<UserSummaryDto>>.Failure("El usuario actual no existe.");
        }

        var isAdmin = currentUser.Roles.Any(r => string.Equals(r.Code, RoleCodes.Admin, StringComparison.OrdinalIgnoreCase));
        if (!isAdmin)
        {
            return OperationResult<IReadOnlyCollection<UserSummaryDto>>.Failure("No tiene permisos para listar los usuarios.");
        }

        var users = await _userRepository.GetAllAsync(cancellationToken);
        var summaries = users
            .Select(u => new UserSummaryDto
            {
                UserId = u.UserId,
                Username = u.Username,
                Email = u.Email,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                LastLoginAt = u.LastLoginAt,
                Roles = u.Roles.Select(r => r.Code).ToArray()
            })
            .OrderBy(u => u.Username, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return OperationResult<IReadOnlyCollection<UserSummaryDto>>.Success(summaries);
    }
}
