using System;
using System.Collections.Generic;

namespace financialApi.Infraestructure.Persistence.Entities;

public class InvoiceStatusData
{
    public Guid InvoiceStatusId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public ICollection<InvoiceData> Invoices { get; set; } = new List<InvoiceData>();
}
