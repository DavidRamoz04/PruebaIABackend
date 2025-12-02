using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Constants;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;
using financialApi.Application.Repositories;
using financialApi.Application.Services;

namespace financialApi.Application.UseCases.Users;

public class LoginUseCase : ILoginUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IDateTimeProvider _dateTimeProvider;

    public LoginUseCase(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IDateTimeProvider dateTimeProvider)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<OperationResult<LoginResponseDto>> ExecuteAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            return OperationResult<LoginResponseDto>.Failure("La solicitud es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(request.Identifier))
        {
            return OperationResult<LoginResponseDto>.Failure("El identificador es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            return OperationResult<LoginResponseDto>.Failure("La contraseña es obligatoria.");
        }

        var identifier = request.Identifier.Trim();

        var user = await _userRepository.GetByUsernameAsync(identifier, cancellationToken)
                   ?? await _userRepository.GetByEmailAsync(identifier, cancellationToken);

        if (user is null)
        {
            return OperationResult<LoginResponseDto>.Failure("El usuario o la contraseña son incorrectos.");
        }

        if (!_passwordHasher.VerifyHashedPassword(user.PasswordHash, request.Password))
        {
            return OperationResult<LoginResponseDto>.Failure("El usuario o la contraseña son incorrectos.");
        }

        if (!user.IsActive)
        {
            return OperationResult<LoginResponseDto>.Failure("El usuario se encuentra inactivo.");
        }

        user.UpdateLastLogin(_dateTimeProvider.UtcNow);
        await _userRepository.UpdateAsync(user, cancellationToken);

        var response = new LoginResponseDto
        {
            UserId = user.UserId,
            Username = user.Username,
            Email = user.Email,
            Roles = user.Roles.Select(r => r.Code).ToArray(),
            IsActive = user.IsActive,
            LastLoginAt = user.LastLoginAt
        };

        return OperationResult<LoginResponseDto>.Success(response);
    }
}
