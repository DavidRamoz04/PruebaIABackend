using System;
using System.Collections.Generic;

namespace financialApi.Infraestructure.Persistence.Entities;

public class ResidentData
{
    public Guid ResidentId { get; set; }
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? DocumentNumber { get; set; }
    public string ApartmentCode { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsActive { get; set; }

    public UserAccountData User { get; set; } = null!;
    public ICollection<InvoiceData> Invoices { get; set; } = new List<InvoiceData>();
}
