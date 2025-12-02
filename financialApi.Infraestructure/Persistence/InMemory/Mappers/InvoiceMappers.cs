using System.Collections.Generic;
using System.Linq;
using financialApi.Domain.Entities;
using financialApi.Domain.ValueObjects;

namespace financialApi.Infraestructure.Persistence.InMemory.Mappers;

internal static class InvoiceMappers
{
    public static InMemoryDataStore.InvoiceData ToData(Invoice invoice) =>
        new(invoice.InvoiceId,
            invoice.ResidentId,
            invoice.InvoiceStatusId,
            invoice.Prefix,
            invoice.InvoiceNumber,
            invoice.InvoiceCode,
            invoice.IssueDate,
            invoice.DueDate,
            invoice.CutoffDate,
            invoice.TotalAmount.Value,
            invoice.Observation,
            invoice.CreatedAt,
            invoice.UpdatedAt);

    public static IEnumerable<InMemoryDataStore.InvoiceItemData> ToItemData(Invoice invoice) =>
        invoice.Items.Select(item => new InMemoryDataStore.InvoiceItemData(
            item.InvoiceItemId,
            invoice.InvoiceId,
            item.ChargeTypeId,
            item.Description,
            item.Quantity,
            item.UnitAmount.Value,
            item.TotalAmount.Value));

    public static Invoice ToDomain(InMemoryDataStore.InvoiceData data, IEnumerable<InvoiceItem> items)
        => Invoice.Restore(data.InvoiceId,
            data.ResidentId,
            data.InvoiceStatusId,
            data.Prefix,
            data.InvoiceNumber,
            data.IssueDate,
            data.DueDate,
            data.CutoffDate,
            Money.From(data.TotalAmount),
            data.Observation,
            data.CreatedAt,
            data.UpdatedAt,
            items);

    public static InvoiceItem ToDomain(InMemoryDataStore.InvoiceItemData data)
        => InvoiceItem.Restore(data.InvoiceItemId,
            data.InvoiceId,
            data.ChargeTypeId,
            data.Description,
            data.Quantity,
            Money.From(data.UnitAmount),
            Money.From(data.TotalAmount));
}
