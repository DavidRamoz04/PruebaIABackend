using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Repositories;
using financialApi.Domain.Entities;
using financialApi.Infraestructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace financialApi.Infraestructure.Persistence.Repositories;

public class InvoiceStatusRepository : IInvoiceStatusRepository
{
    private readonly DataBaseContext _context;

    public InvoiceStatusRepository(DataBaseContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<InvoiceStatus>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var statuses = await _context.InvoiceStatuses
            .AsNoTracking()
            .OrderBy(s => s.Code)
            .ToListAsync(cancellationToken);

        return statuses.Select(ToDomain).ToList();
    }

    public async Task<InvoiceStatus?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return null;
        }

        var normalized = code.Trim().ToUpperInvariant();

        var status = await _context.InvoiceStatuses
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Code.ToUpper() == normalized, cancellationToken);

        return status is null ? null : ToDomain(status);
    }

    public async Task<InvoiceStatus?> GetByIdAsync(Guid invoiceStatusId, CancellationToken cancellationToken = default)
    {
        var status = await _context.InvoiceStatuses
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.InvoiceStatusId == invoiceStatusId, cancellationToken);

        return status is null ? null : ToDomain(status);
    }

    private static InvoiceStatus ToDomain(Entities.InvoiceStatusData data)
        => InvoiceStatus.Restore(data.InvoiceStatusId, data.Code, data.Name);
}
