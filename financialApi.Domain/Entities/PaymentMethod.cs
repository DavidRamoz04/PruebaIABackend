using System;

namespace financialApi.Domain.Entities;

public class PaymentMethod
{
    private PaymentMethod()
    {
        Code = string.Empty;
        Name = string.Empty;
        Description = string.Empty;
    }

    private PaymentMethod(Guid paymentMethodId, string code, string name, string? description)
    {
        PaymentMethodId = paymentMethodId;
        Code = code;
        Name = name;
        Description = description ?? string.Empty;
    }

    public Guid PaymentMethodId { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }

    public static PaymentMethod Create(string code, string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("El código es obligatorio.", nameof(code));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre es obligatorio.", nameof(name));

        return new PaymentMethod(Guid.NewGuid(), code.Trim().ToUpperInvariant(), name.Trim(), description?.Trim());
    }

    public static PaymentMethod Restore(Guid paymentMethodId, string code, string name, string description)
        => new(paymentMethodId, code, name, description);
}
