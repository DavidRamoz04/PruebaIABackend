using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;
using financialApi.Application.Repositories;
using financialApi.Application.Services;
using financialApi.Domain.Entities;
using financialApi.Domain.Exceptions;

namespace financialApi.Application.UseCases.Users;

public class RegisterUserUseCase : IRegisterUserUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IDateTimeProvider _dateTimeProvider;

    public RegisterUserUseCase(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IPasswordHasher passwordHasher,
        IDateTimeProvider dateTimeProvider)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _passwordHasher = passwordHasher;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<OperationResult<RegisterUserResponseDto>> ExecuteAsync(RegisterUserRequestDto request, CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            return OperationResult<RegisterUserResponseDto>.Failure("La solicitud es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(request.Username))
        {
            return OperationResult<RegisterUserResponseDto>.Failure("El nombre de usuario es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return OperationResult<RegisterUserResponseDto>.Failure("El correo electrónico es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            return OperationResult<RegisterUserResponseDto>.Failure("La contraseña es obligatoria.");
        }

        var existingByUsername = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);
        if (existingByUsername is not null)
        {
            return OperationResult<RegisterUserResponseDto>.Failure("El nombre de usuario ya está en uso.");
        }

        var existingByEmail = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingByEmail is not null)
        {
            return OperationResult<RegisterUserResponseDto>.Failure("El correo electrónico ya está en uso.");
        }

        var requestedRoles = request.Roles?.Where(r => !string.IsNullOrWhiteSpace(r)).Select(r => r.ToUpperInvariant()).Distinct().ToArray() ?? Array.Empty<string>();
        if (requestedRoles.Length == 0)
        {
            return OperationResult<RegisterUserResponseDto>.Failure("Debe proporcionar al menos un rol.");
        }

        var roles = await _roleRepository.GetByCodesAsync(requestedRoles, cancellationToken);
        var missingRoles = requestedRoles.Except(roles.Select(r => r.Code), StringComparer.OrdinalIgnoreCase).ToArray();
        if (missingRoles.Length > 0)
        {
            return OperationResult<RegisterUserResponseDto>.Failure($"Los siguientes roles no existen: {string.Join(", ", missingRoles)}");
        }

        try
        {
            var passwordHash = _passwordHasher.HashPassword(request.Password);
            var utcNow = _dateTimeProvider.UtcNow;
            var user = UserAccount.Create(request.Username, request.Email, passwordHash, utcNow);

            foreach (var role in roles)
            {
                user.AssignRole(role);
            }

            await _userRepository.AddAsync(user, cancellationToken);

            var response = new RegisterUserResponseDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                Roles = user.Roles.Select(r => r.Code).ToArray()
            };

            return OperationResult<RegisterUserResponseDto>.Success(response);
        }
        catch (DomainException ex)
        {
            return OperationResult<RegisterUserResponseDto>.Failure(ex.Message);
        }
    }
}
