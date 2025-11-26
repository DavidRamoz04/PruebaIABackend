using System;
using financialApi.Domain.Exceptions;
using financialApi.Domain.ValueObjects;

namespace financialApi.Domain.Entities;

public class Resident
{
    private Resident()
    {
        FullName = string.Empty;
        ApartmentCode = ApartmentCode.Empty;
    }

    private Resident(Guid residentId, Guid userId, string fullName, ApartmentCode apartmentCode, string? documentNumber, string? phone, bool isActive)
    {
        ResidentId = residentId;
        UserId = userId;
        FullName = fullName;
        ApartmentCode = apartmentCode;
        DocumentNumber = documentNumber;
        Phone = phone;
        IsActive = isActive;
    }

    public Guid ResidentId { get; private set; }
    public Guid UserId { get; private set; }
    public string FullName { get; private set; }
    public string? DocumentNumber { get; private set; }
    public ApartmentCode ApartmentCode { get; private set; }
    public string? Phone { get; private set; }
    public bool IsActive { get; private set; }

    public static Resident Create(Guid userId, string fullName, string apartmentCode, string? documentNumber, string? phone)
    {
        if (userId == Guid.Empty)
            throw new DomainException("El usuario es obligatorio para el residente.");

        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("El nombre completo es obligatorio.");

        if (string.IsNullOrWhiteSpace(apartmentCode))
            throw new DomainException("El código de apartamento es obligatorio.");

        var apartmentCodeVo = ApartmentCode.Create(apartmentCode);

        return new Resident(Guid.NewGuid(), userId, fullName.Trim(), apartmentCodeVo,
            string.IsNullOrWhiteSpace(documentNumber) ? null : documentNumber.Trim(),
            string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(), true);
    }

    public static Resident Restore(Guid residentId, Guid userId, string fullName, string? documentNumber, ApartmentCode apartmentCode, string? phone, bool isActive)
        => new(residentId, userId, fullName, apartmentCode, documentNumber, phone, isActive);

    public void UpdateContact(string? phone) => Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();

    public void Deactivate() => IsActive = false;

    public void Activate() => IsActive = true;
}
