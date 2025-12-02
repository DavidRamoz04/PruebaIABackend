using System;
using System.Collections.Generic;

namespace financialApi.Infraestructure.Persistence.Entities;

public class InvoiceData
{
    public Guid InvoiceId { get; set; }
    public Guid ResidentId { get; set; }
    public Guid InvoiceStatusId { get; set; }
    public string Prefix { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public string? InvoiceCode { get; set; }
    public DateOnly IssueDate { get; set; }
    public DateOnly DueDate { get; set; }
    public DateOnly CutoffDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Observation { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ResidentData Resident { get; set; } = null!;
    public InvoiceStatusData InvoiceStatus { get; set; } = null!;
    public ICollection<InvoiceItemData> Items { get; set; } = new List<InvoiceItemData>();
    public ICollection<PaymentData> Payments { get; set; } = new List<PaymentData>();
}
