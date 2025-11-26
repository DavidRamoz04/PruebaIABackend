using System;
using financialApi.Domain.Exceptions;

namespace financialApi.Domain.ValueObjects;

public sealed class ApartmentCode : IEquatable<ApartmentCode>
{
    public const int MaxLength = 20;

    private ApartmentCode()
    {
        Value = string.Empty;
    }

    private ApartmentCode(string value)
    {
        Value = value;
    }

    public string Value { get; private set; }

    public static ApartmentCode Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ValidationException("El código de apartamento es obligatorio.");

        var formatted = value.Trim().ToUpperInvariant();
        if (formatted.Length > MaxLength)
            throw new ValidationException($"El código de apartamento no puede exceder {MaxLength} caracteres.");

        return new ApartmentCode(formatted);
    }

    public static ApartmentCode FromExisting(string value)
        => string.IsNullOrWhiteSpace(value) ? Empty : new ApartmentCode(value);

    public static ApartmentCode Empty { get; } = new();

    public override string ToString() => Value;

    public bool Equals(ApartmentCode? other) => other is not null && string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => obj is ApartmentCode other && Equals(other);

    public override int GetHashCode() => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    public static implicit operator string(ApartmentCode apartmentCode) => apartmentCode.Value;
}
