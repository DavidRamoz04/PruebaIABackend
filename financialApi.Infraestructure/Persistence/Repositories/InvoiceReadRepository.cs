using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;
using financialApi.Application.Repositories;
using financialApi.Application.Services;
using financialApi.Infraestructure.Persistence.Context;
using financialApi.Infraestructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace financialApi.Infraestructure.Persistence.Repositories;

public class InvoiceReadRepository : IInvoiceReadRepository
{
    private const int DaysToDueSoon = 5;

    private readonly DataBaseContext _context;
    private readonly IDateTimeProvider _dateTimeProvider;

    public InvoiceReadRepository(DataBaseContext context, IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<IReadOnlyCollection<InvoiceSummaryDto>> GetResidentInvoicesAsync(Guid residentId, InvoiceSummaryFilterDto filter, CancellationToken cancellationToken = default)
    {
        var query = BuildBaseQuery()
            .Where(i => i.ResidentId == residentId);

        query = ApplyCommonFilters(query, filter);

        query = filter.SortDescending
            ? query.OrderByDescending(i => i.IssueDate)
            : query.OrderBy(i => i.IssueDate);

        var invoices = await query
            .ToListAsync(cancellationToken);

        return invoices
            .Select(MapSummary)
            .ToList();
    }

    public async Task<IReadOnlyCollection<InvoiceSummaryDto>> GetAdminInvoicesAsync(InvoiceSummaryFilterDto filter, CancellationToken cancellationToken = default)
    {
        var query = BuildBaseQuery();

        if (filter.StatusCodes is { Count: > 0 })
        {
            var normalized = filter.StatusCodes
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .Select(code => code.Trim().ToUpperInvariant())
                .ToArray();

            if (normalized.Length > 0)
            {
                query = query.Where(i => normalized.Contains(i.InvoiceStatus.Code.ToUpper())) ;
            }
        }

        query = ApplyCommonFilters(query, filter);

        query = filter.SortDescending
            ? query.OrderByDescending(i => i.IssueDate)
            : query.OrderBy(i => i.IssueDate);

        var invoices = await query
            .ToListAsync(cancellationToken);

        return invoices
            .Select(MapSummary)
            .ToList();
    }

    public async Task<InvoiceDetailDto?> GetInvoiceDetailAsync(Guid invoiceId, CancellationToken cancellationToken = default)
    {
        var invoice = await _context.Invoices
            .AsNoTracking()
            .Include(i => i.Resident)
                .ThenInclude(r => r.User)
            .Include(i => i.InvoiceStatus)
            .Include(i => i.Items)
                .ThenInclude(ii => ii.ChargeType)
            .Include(i => i.Payments)
                .ThenInclude(p => p.PaymentMethod)
            .FirstOrDefaultAsync(i => i.InvoiceId == invoiceId, cancellationToken);

        if (invoice is null)
        {
            return null;
        }

        var summary = MapSummary(invoice);

        var items = invoice.Items
            .OrderBy(ii => ii.Description)
            .Select(ii => new InvoiceItemDetailDto
            {
                InvoiceItemId = ii.InvoiceItemId,
                ChargeTypeCode = ii.ChargeType?.Code ?? string.Empty,
                ChargeTypeName = ii.ChargeType?.Name ?? string.Empty,
                Description = ii.Description,
                Quantity = ii.Quantity,
                UnitAmount = ii.UnitAmount,
                TotalAmount = ii.TotalAmount
            })
            .ToList();

        var payments = invoice.Payments
            .OrderByDescending(p => p.PaymentDate)
            .Select(p => new InvoicePaymentDetailDto
            {
                PaymentId = p.PaymentId,
                PaymentDate = p.PaymentDate,
                Amount = p.Amount,
                IsAbono = p.IsAbono,
                PaymentMethodCode = p.PaymentMethod?.Code ?? string.Empty,
                PaymentMethodName = p.PaymentMethod?.Name ?? string.Empty,
                Reference = p.Reference ?? string.Empty,
                CreatedByUserId = p.CreatedByUserId
            })
            .ToList();

        return new InvoiceDetailDto
        {
            InvoiceId = summary.InvoiceId,
            ResidentId = summary.ResidentId,
            ResidentName = summary.ResidentName,
            ResidentEmail = summary.ResidentEmail,
            ApartmentCode = summary.ApartmentCode,
            InvoiceCode = summary.InvoiceCode,
            Prefix = summary.Prefix,
            InvoiceNumber = summary.InvoiceNumber,
            IssueDate = summary.IssueDate,
            DueDate = summary.DueDate,
            CutoffDate = summary.CutoffDate,
            TotalAmount = summary.TotalAmount,
            TotalPaid = summary.TotalPaid,
            Balance = summary.Balance,
            TotalAbono = summary.TotalAbono,
            InvoiceStatusCode = summary.InvoiceStatusCode,
            InvoiceStatusName = summary.InvoiceStatusName,
            Observation = summary.Observation,
            ColorCode = summary.ColorCode,
            DisplayStatus = summary.DisplayStatus,
            IsOverdue = summary.IsOverdue,
            IsSettled = summary.IsSettled,
            IsDueSoon = summary.IsDueSoon,
            DaysToDueDate = summary.DaysToDueDate,
            Items = items,
            Payments = payments
        };
    }

    private IQueryable<InvoiceData> BuildBaseQuery()
        => _context.Invoices
            .AsNoTracking()
            .Include(i => i.Resident)
                .ThenInclude(r => r.User)
            .Include(i => i.InvoiceStatus)
            .Include(i => i.Payments);

    private static IQueryable<InvoiceData> ApplyCommonFilters(IQueryable<InvoiceData> query, InvoiceSummaryFilterDto filter)
    {
        if (filter.FromIssueDate.HasValue)
        {
            query = query.Where(i => i.IssueDate >= filter.FromIssueDate.Value);
        }

        if (filter.ToIssueDate.HasValue)
        {
            query = query.Where(i => i.IssueDate <= filter.ToIssueDate.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.InvoiceNumber))
        {
            var invoiceNumber = filter.InvoiceNumber.Trim();
            query = query.Where(i => i.InvoiceNumber == invoiceNumber);
        }

        return query;
    }

    private InvoiceSummaryDto MapSummary(InvoiceData invoice)
    {
        var resident = invoice.Resident;
        var user = resident?.User;
        var status = invoice.InvoiceStatus;
        var payments = invoice.Payments ?? new List<PaymentData>();

        var totalPaid = Math.Round(payments.Sum(p => p.Amount), 2, MidpointRounding.AwayFromZero);
        var totalAbono = Math.Round(payments.Where(p => p.IsAbono).Sum(p => p.Amount), 2, MidpointRounding.AwayFromZero);
        var rawBalance = Math.Round(invoice.TotalAmount - totalPaid, 2, MidpointRounding.AwayFromZero);
        var balance = rawBalance < 0 ? 0 : rawBalance;

        var today = DateOnly.FromDateTime(_dateTimeProvider.UtcNow);
        var daysToDueDate = invoice.DueDate.DayNumber - today.DayNumber;

        var isSettled = balance <= 0;
        var isOverdue = !isSettled && invoice.DueDate < today;
        var isDueSoon = !isSettled && !isOverdue && daysToDueDate <= DaysToDueSoon;

        var colorCode = isSettled
            ? "#198754"
            : isOverdue
                ? "#DC3545"
                : isDueSoon
                    ? "#FFC107"
                    : "#0D6EFD";

        var displayStatus = isSettled
            ? "Pagada"
            : isOverdue
                ? "En mora"
                : isDueSoon
                    ? "Próxima a vencer"
                    : status?.Name ?? "Pendiente";

        return new InvoiceSummaryDto
        {
            InvoiceId = invoice.InvoiceId,
            ResidentId = invoice.ResidentId,
            ResidentName = resident?.FullName ?? string.Empty,
            ResidentEmail = user?.Email ?? string.Empty,
            ApartmentCode = resident?.ApartmentCode ?? string.Empty,
            InvoiceCode = invoice.InvoiceCode,
            Prefix = invoice.Prefix,
            InvoiceNumber = invoice.InvoiceNumber,
            IssueDate = invoice.IssueDate,
            DueDate = invoice.DueDate,
            CutoffDate = invoice.CutoffDate,
            TotalAmount = invoice.TotalAmount,
            TotalPaid = totalPaid,
            Balance = balance,
            TotalAbono = totalAbono,
            InvoiceStatusCode = status?.Code ?? string.Empty,
            InvoiceStatusName = status?.Name ?? string.Empty,
            Observation = invoice.Observation ?? string.Empty,
            ColorCode = colorCode,
            DisplayStatus = displayStatus,
            IsOverdue = isOverdue,
            IsSettled = isSettled,
            IsDueSoon = isDueSoon,
            DaysToDueDate = daysToDueDate,
        };
    }
}
