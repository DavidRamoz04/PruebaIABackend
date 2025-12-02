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
using financialApi.Domain.Entities;
using financialApi.Domain.Exceptions;

namespace financialApi.Application.UseCases.Users;

public class RegisterUserUseCase : IRegisterUserUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IResidentRepository _residentRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IDateTimeProvider _dateTimeProvider;

    public RegisterUserUseCase(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IResidentRepository residentRepository,
        IPasswordHasher passwordHasher,
        IDateTimeProvider dateTimeProvider)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _residentRepository = residentRepository;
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

            Guid? residentId = null;
            string? residentApartmentCode = null;
            var hasResidentRole = roles.Any(r => string.Equals(r.Code, RoleCodes.Resident, StringComparison.OrdinalIgnoreCase));

            if (hasResidentRole)
            {
                var profile = request.ResidentProfile;
                if (profile is null)
                {
                    await _userRepository.DeleteAsync(user.UserId, cancellationToken);
                    return OperationResult<RegisterUserResponseDto>.Failure("Los datos del residente son obligatorios para usuarios con rol RESIDENT.");
                }

                var apartmentExists = await _residentRepository.ApartmentCodeExistsAsync(profile.ApartmentCode, cancellationToken);
                if (apartmentExists)
                {
                    await _userRepository.DeleteAsync(user.UserId, cancellationToken);
                    return OperationResult<RegisterUserResponseDto>.Failure("El código de apartamento ya está asociado a otro residente.");
                }

                if (!string.IsNullOrWhiteSpace(profile.DocumentNumber))
                {
                    var documentExists = await _residentRepository.DocumentNumberExistsAsync(profile.DocumentNumber, cancellationToken);
                    if (documentExists)
                    {
                        await _userRepository.DeleteAsync(user.UserId, cancellationToken);
                        return OperationResult<RegisterUserResponseDto>.Failure("El documento ya está registrado para otro residente.");
                    }
                }

                try
                {
                    var resident = Resident.Create(user.UserId, profile.FullName, profile.ApartmentCode, profile.DocumentNumber, profile.Phone);
                    await _residentRepository.AddAsync(resident, cancellationToken);
                    residentId = resident.ResidentId;
                    residentApartmentCode = resident.ApartmentCode;
                }
                catch (DomainException ex)
                {
                    await _userRepository.DeleteAsync(user.UserId, cancellationToken);
                    return OperationResult<RegisterUserResponseDto>.Failure(ex.Message);
                }
            }

            var response = new RegisterUserResponseDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                Roles = user.Roles.Select(r => r.Code).ToArray(),
                ResidentId = residentId,
                ResidentApartmentCode = residentApartmentCode
            };

            return OperationResult<RegisterUserResponseDto>.Success(response);
        }
        catch (DomainException ex)
        {
            return OperationResult<RegisterUserResponseDto>.Failure(ex.Message);
        }
    }
}
