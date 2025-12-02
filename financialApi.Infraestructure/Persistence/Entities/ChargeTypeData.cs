using System;
using System.Collections.Generic;

namespace financialApi.Infraestructure.Persistence.Entities;

public class ChargeTypeData
{
    public Guid ChargeTypeId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<InvoiceItemData> InvoiceItems { get; set; } = new List<InvoiceItemData>();
}
