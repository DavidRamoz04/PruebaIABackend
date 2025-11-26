using System;
using System.Text.RegularExpressions;
using financialApi.Domain.Exceptions;

namespace financialApi.Domain.ValueObjects;

public sealed class Username : IEquatable<Username>
{
    public const int MaxLength = 50;
    private static readonly Regex AllowedCharacters = new("^[a-zA-Z0-9_.-]+$", RegexOptions.Compiled);

    private Username()
    {
        Value = string.Empty;
    }

    private Username(string value)
    {
        Value = value;
    }

    public string Value { get; private set; }

    public static Username Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ValidationException("El nombre de usuario es obligatorio.");
        }

        var trimmed = value.Trim();

        if (trimmed.Length > MaxLength)
        {
            throw new ValidationException($"El nombre de usuario no puede exceder {MaxLength} caracteres.");
        }

        if (!AllowedCharacters.IsMatch(trimmed))
        {
            throw new ValidationException("El nombre de usuario contiene caracteres inválidos.");
        }

        return new Username(trimmed);
    }

    public static Username FromExisting(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Empty;
        }

        return new Username(value);
    }

    public static Username Empty { get; } = new();

    public override string ToString() => Value;

    public bool Equals(Username? other) => other is not null && Value == other.Value;

    public override bool Equals(object? obj) => obj is Username other && Equals(other);

    public override int GetHashCode() => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    public static implicit operator string(Username username) => username.Value;
}
