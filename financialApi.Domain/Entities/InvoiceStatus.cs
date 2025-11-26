using System;

namespace financialApi.Domain.Entities;

public class InvoiceStatus
{
    private InvoiceStatus()
    {
        Code = string.Empty;
        Name = string.Empty;
    }

    private InvoiceStatus(Guid invoiceStatusId, string code, string name)
    {
        InvoiceStatusId = invoiceStatusId;
        Code = code;
        Name = name;
    }

    public Guid InvoiceStatusId { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }

    public static InvoiceStatus Create(string code, string name)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("El código es obligatorio.", nameof(code));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre es obligatorio.", nameof(name));

        return new InvoiceStatus(Guid.NewGuid(), code.Trim().ToUpperInvariant(), name.Trim());
    }

    public static InvoiceStatus Restore(Guid invoiceStatusId, string code, string name)
        => new(invoiceStatusId, code, name);
}
