using System;

namespace financialApi.Infraestructure.Persistence.Entities;

public class InvoiceItemData
{
    public Guid InvoiceItemId { get; set; }
    public Guid InvoiceId { get; set; }
    public Guid ChargeTypeId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public InvoiceData Invoice { get; set; } = null!;
    public ChargeTypeData ChargeType { get; set; } = null!;
}
