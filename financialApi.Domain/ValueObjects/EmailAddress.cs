using System;
using System.Text.RegularExpressions;
using financialApi.Domain.Exceptions;

namespace financialApi.Domain.ValueObjects;

public sealed class EmailAddress : IEquatable<EmailAddress>
{
    private static readonly Regex EmailRegex = new(
        "^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private EmailAddress()
    {
        Value = string.Empty;
    }

    private EmailAddress(string value)
    {
        Value = value;
    }

    public string Value { get; private set; }

    public static EmailAddress Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ValidationException("El correo electrónico es obligatorio.");

        var trimmed = value.Trim();
        if (!EmailRegex.IsMatch(trimmed))
            throw new ValidationException("El correo electrónico no tiene un formato válido.");

        return new EmailAddress(trimmed.ToLowerInvariant());
    }

    public static EmailAddress FromExisting(string value)
        => string.IsNullOrWhiteSpace(value) ? Empty : new EmailAddress(value);

    public static EmailAddress Empty { get; } = new();

    public override string ToString() => Value;

    public bool Equals(EmailAddress? other) => other is not null && string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => obj is EmailAddress other && Equals(other);

    public override int GetHashCode() => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    public static implicit operator string(EmailAddress email) => email.Value;
}
