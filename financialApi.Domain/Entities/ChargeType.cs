using System;

namespace financialApi.Domain.Entities;

public class ChargeType
{
    private ChargeType()
    {
        Code = string.Empty;
        Name = string.Empty;
        Description = string.Empty;
    }

    private ChargeType(Guid chargeTypeId, string code, string name, string? description)
    {
        ChargeTypeId = chargeTypeId;
        Code = code;
        Name = name;
        Description = description ?? string.Empty;
    }

    public Guid ChargeTypeId { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }

    public static ChargeType Create(string code, string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("El código es obligatorio.", nameof(code));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre es obligatorio.", nameof(name));

        return new ChargeType(Guid.NewGuid(), code.Trim().ToUpperInvariant(), name.Trim(), description?.Trim());
    }

    public static ChargeType Restore(Guid chargeTypeId, string code, string name, string description)
        => new(chargeTypeId, code, name, description);
}
