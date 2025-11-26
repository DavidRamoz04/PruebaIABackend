using System;
using financialApi.Domain.Exceptions;

namespace financialApi.Domain.ValueObjects;

public readonly struct Money : IEquatable<Money>
{
    public Money(decimal amount)
    {
        Value = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
    }

    public decimal Value { get; }

    public static Money From(decimal amount) => new(amount);

    public Money Add(Money other) => new(Value + other.Value);

    public Money Subtract(Money other) => new(Value - other.Value);

    public Money Multiply(decimal factor) => new(Value * factor);

    public bool Equals(Money other) => Value == other.Value;

    public override bool Equals(object? obj) => obj is Money other && Equals(other);

    public override int GetHashCode() => Value.GetHashCode();

    public override string ToString() => Value.ToString("0.00");

    public static Money Zero => new(0m);

    public static Money EnsureNonNegative(decimal amount)
    {
        if (amount < 0)
        {
            throw new ValidationException("El valor monetario no puede ser negativo.");
        }

        return new Money(amount);
    }

    public static implicit operator decimal(Money money) => money.Value;
}
