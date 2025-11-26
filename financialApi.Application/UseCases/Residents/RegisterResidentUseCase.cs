using System;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;
using financialApi.Application.Repositories;
using financialApi.Domain.Entities;
using financialApi.Domain.Exceptions;

namespace financialApi.Application.UseCases.Residents;

public class RegisterResidentUseCase : IRegisterResidentUseCase
{
    private readonly IResidentRepository _residentRepository;
    private readonly IUserRepository _userRepository;

    public RegisterResidentUseCase(IResidentRepository residentRepository, IUserRepository userRepository)
    {
        _residentRepository = residentRepository;
        _userRepository = userRepository;
    }

    public async Task<OperationResult<RegisterResidentResponseDto>> ExecuteAsync(RegisterResidentRequestDto request, CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            return OperationResult<RegisterResidentResponseDto>.Failure("La solicitud es obligatoria.");
        }

        if (request.UserId == Guid.Empty)
        {
            return OperationResult<RegisterResidentResponseDto>.Failure("El identificador de usuario es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            return OperationResult<RegisterResidentResponseDto>.Failure("El nombre completo es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.ApartmentCode))
        {
            return OperationResult<RegisterResidentResponseDto>.Failure("El código de apartamento es obligatorio.");
        }

        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return OperationResult<RegisterResidentResponseDto>.Failure("El usuario no existe.");
        }

        var existingResidentByUser = await _residentRepository.GetByUserIdAsync(request.UserId, cancellationToken);
        if (existingResidentByUser is not null)
        {
            return OperationResult<RegisterResidentResponseDto>.Failure("El usuario ya tiene un residente asociado.");
        }

        var apartmentExists = await _residentRepository.ApartmentCodeExistsAsync(request.ApartmentCode, cancellationToken);
        if (apartmentExists)
        {
            return OperationResult<RegisterResidentResponseDto>.Failure("El código de apartamento ya está asociado a otro residente.");
        }

        if (!string.IsNullOrWhiteSpace(request.DocumentNumber))
        {
            var documentExists = await _residentRepository.DocumentNumberExistsAsync(request.DocumentNumber, cancellationToken);
            if (documentExists)
            {
                return OperationResult<RegisterResidentResponseDto>.Failure("El documento ya está registrado para otro residente.");
            }
        }

        try
        {
            var resident = Resident.Create(request.UserId, request.FullName, request.ApartmentCode, request.DocumentNumber, request.Phone);
            await _residentRepository.AddAsync(resident, cancellationToken);

            var response = new RegisterResidentResponseDto
            {
                ResidentId = resident.ResidentId,
                UserId = resident.UserId,
                FullName = resident.FullName,
                ApartmentCode = resident.ApartmentCode
            };

            return OperationResult<RegisterResidentResponseDto>.Success(response);
        }
        catch (DomainException ex)
        {
            return OperationResult<RegisterResidentResponseDto>.Failure(ex.Message);
        }
    }
}
