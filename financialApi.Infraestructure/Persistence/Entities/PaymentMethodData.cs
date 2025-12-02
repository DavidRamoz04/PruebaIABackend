using System;
using System.Collections.Generic;

namespace financialApi.Infraestructure.Persistence.Entities;

public class PaymentMethodData
{
    public Guid PaymentMethodId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<PaymentData> Payments { get; set; } = new List<PaymentData>();
}
