using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Repositories;
using financialApi.Domain.Entities;
using financialApi.Domain.ValueObjects;
using financialApi.Infraestructure.Persistence.Context;
using financialApi.Infraestructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace financialApi.Infraestructure.Persistence.Repositories;

public class InvoiceRepository : IInvoiceRepository
{
    private readonly DataBaseContext _context;

    public InvoiceRepository(DataBaseContext context)
    {
        _context = context;
    }

    public async Task<Invoice?> GetByIdAsync(Guid invoiceId, CancellationToken cancellationToken = default)
    {
        var invoice = await _context.Invoices
            .AsNoTracking()
            .Include(i => i.Items)
            .Include(i => i.Payments)
            .FirstOrDefaultAsync(i => i.InvoiceId == invoiceId, cancellationToken);

        if (invoice is null)
        {
            return null;
        }

        return ToDomain(invoice);
    }

    public async Task<bool> ExistsByPrefixAndNumberAsync(string prefix, string invoiceNumber, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prefix) || string.IsNullOrWhiteSpace(invoiceNumber))
        {
            return false;
        }

        var normalizedPrefix = prefix.Trim().ToUpperInvariant();
        var normalizedNumber = invoiceNumber.Trim();

        return await _context.Invoices
            .AnyAsync(i => i.Prefix == normalizedPrefix && i.InvoiceNumber == normalizedNumber, cancellationToken);
    }

    public async Task AddAsync(Invoice invoice, CancellationToken cancellationToken = default)
    {
        var data = ToData(invoice);
        await _context.Invoices.AddAsync(data, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Invoice invoice, CancellationToken cancellationToken = default)
    {
        var existing = await _context.Invoices
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.InvoiceId == invoice.InvoiceId, cancellationToken);

        if (existing is null)
        {
            await AddAsync(invoice, cancellationToken);
            return;
        }

        existing.InvoiceStatusId = invoice.InvoiceStatusId;
        existing.Prefix = invoice.Prefix;
        existing.InvoiceNumber = invoice.InvoiceNumber;
        existing.InvoiceCode = invoice.InvoiceCode;
        existing.IssueDate = invoice.IssueDate;
        existing.DueDate = invoice.DueDate;
        existing.CutoffDate = invoice.CutoffDate;
        existing.TotalAmount = invoice.TotalAmount;
        existing.Observation = invoice.Observation;
        existing.CreatedAt = invoice.CreatedAt;
        existing.UpdatedAt = invoice.UpdatedAt;

        _context.InvoiceItems.RemoveRange(existing.Items);
        existing.Items.Clear();

        foreach (var item in invoice.Items)
        {
            existing.Items.Add(new InvoiceItemData
            {
                InvoiceItemId = item.InvoiceItemId,
                InvoiceId = invoice.InvoiceId,
                ChargeTypeId = item.ChargeTypeId,
                Description = item.Description,
                Quantity = item.Quantity,
                UnitAmount = item.UnitAmount.Value,
                TotalAmount = item.TotalAmount.Value
            });
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private static Invoice ToDomain(InvoiceData data)
    {
        var items = data.Items.Select(ii => InvoiceItem.Restore(
            ii.InvoiceItemId,
            ii.InvoiceId,
            ii.ChargeTypeId,
            ii.Description,
            ii.Quantity,
            Money.From(ii.UnitAmount),
            Money.From(ii.TotalAmount))).ToList();

        return Invoice.Restore(
            data.InvoiceId,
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
    }

    private static InvoiceData ToData(Invoice invoice)
    {
        var data = new InvoiceData
        {
            InvoiceId = invoice.InvoiceId,
            ResidentId = invoice.ResidentId,
            InvoiceStatusId = invoice.InvoiceStatusId,
            Prefix = invoice.Prefix,
            InvoiceNumber = invoice.InvoiceNumber,
            InvoiceCode = invoice.InvoiceCode,
            IssueDate = invoice.IssueDate,
            DueDate = invoice.DueDate,
            CutoffDate = invoice.CutoffDate,
            TotalAmount = invoice.TotalAmount.Value,
            Observation = invoice.Observation,
            CreatedAt = invoice.CreatedAt,
            UpdatedAt = invoice.UpdatedAt,
        };

        foreach (var item in invoice.Items)
        {
            data.Items.Add(new InvoiceItemData
            {
                InvoiceItemId = item.InvoiceItemId,
                InvoiceId = invoice.InvoiceId,
                ChargeTypeId = item.ChargeTypeId,
                Description = item.Description,
                Quantity = item.Quantity,
                UnitAmount = item.UnitAmount.Value,
                TotalAmount = item.TotalAmount.Value
            });
        }

        return data;
    }
}
