using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;
using financialApi.Application.Repositories;
using financialApi.Application.Services;

namespace financialApi.Infraestructure.Persistence.InMemory.Repositories;

public class InMemoryInvoiceReadRepository : IInvoiceReadRepository
{
    private readonly InMemoryDataStore _store;
    private readonly IDateTimeProvider _dateTimeProvider;
    private const int DaysToDueSoon = 5;

    public InMemoryInvoiceReadRepository(InMemoryDataStore store, IDateTimeProvider dateTimeProvider)
    {
        _store = store;
        _dateTimeProvider = dateTimeProvider;
    }

    public Task<IReadOnlyCollection<InvoiceSummaryDto>> GetResidentInvoicesAsync(Guid residentId, InvoiceSummaryFilterDto filter, CancellationToken cancellationToken = default)
    {
        var invoiceQuery = _store.Invoices.Where(i => i.ResidentId == residentId);
        invoiceQuery = ApplyCommonFilters(invoiceQuery, filter);

        var summaries = invoiceQuery
            .Select(MapSummary)
            .OrderByDescending(s => s.IssueDate)
            .ToList();

        if (!filter.SortDescending)
        {
            summaries.Reverse();
        }

        return Task.FromResult<IReadOnlyCollection<InvoiceSummaryDto>>(summaries);
    }

    public Task<IReadOnlyCollection<InvoiceSummaryDto>> GetAdminInvoicesAsync(InvoiceSummaryFilterDto filter, CancellationToken cancellationToken = default)
    {
        var invoiceQuery = _store.Invoices.AsEnumerable();

        if (filter.StatusCodes is { Count: > 0 })
        {
            var statusCodeSet = filter.StatusCodes.Select(code => code.ToUpperInvariant()).ToHashSet();
            invoiceQuery = invoiceQuery.Where(i =>
            {
                var status = _store.InvoiceStatuses.FirstOrDefault(s => s.InvoiceStatusId == i.InvoiceStatusId);
                return status is not null && statusCodeSet.Contains(status.Code.ToUpperInvariant());
            });
        }

        invoiceQuery = ApplyCommonFilters(invoiceQuery, filter);

        var summaries = invoiceQuery
            .Select(MapSummary)
            .OrderByDescending(s => s.IssueDate)
            .ToList();

        if (!filter.SortDescending)
        {
            summaries.Reverse();
        }

        return Task.FromResult<IReadOnlyCollection<InvoiceSummaryDto>>(summaries);
    }

    public Task<InvoiceDetailDto?> GetInvoiceDetailAsync(Guid invoiceId, CancellationToken cancellationToken = default)
    {
        var invoiceData = _store.Invoices.FirstOrDefault(i => i.InvoiceId == invoiceId);
        if (invoiceData is null)
        {
            return Task.FromResult<InvoiceDetailDto?>(null);
        }

        var summary = MapSummary(invoiceData);

        var items = _store.InvoiceItems
            .Where(ii => ii.InvoiceId == invoiceId)
            .Select(ii =>
            {
                var chargeType = _store.ChargeTypes.FirstOrDefault(ct => ct.ChargeTypeId == ii.ChargeTypeId);
                return new InvoiceItemDetailDto
                {
                    InvoiceItemId = ii.InvoiceItemId,
                    ChargeTypeCode = chargeType?.Code ?? string.Empty,
                    ChargeTypeName = chargeType?.Name ?? string.Empty,
                    Description = ii.Description,
                    Quantity = ii.Quantity,
                    UnitAmount = ii.UnitAmount,
                    TotalAmount = ii.TotalAmount
                };
            })
            .ToList();

        var payments = _store.Payments
            .Where(p => p.InvoiceId == invoiceId)
            .Select(p =>
            {
                var method = p.PaymentMethodId.HasValue
                    ? _store.PaymentMethods.FirstOrDefault(pm => pm.PaymentMethodId == p.PaymentMethodId.Value)
                    : null;

                return new InvoicePaymentDetailDto
                {
                    PaymentId = p.PaymentId,
                    PaymentDate = p.PaymentDate,
                    Amount = p.Amount,
                    IsAbono = p.IsAbono,
                    PaymentMethodCode = method?.Code ?? string.Empty,
                    PaymentMethodName = method?.Name ?? string.Empty,
                    Reference = p.Reference,
                    CreatedByUserId = p.CreatedByUserId
                };
            })
            .OrderByDescending(p => p.PaymentDate)
            .ToList();

        var detail = new InvoiceDetailDto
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

        return Task.FromResult<InvoiceDetailDto?>(detail);
    }

    private IEnumerable<InMemoryDataStore.InvoiceData> ApplyCommonFilters(IEnumerable<InMemoryDataStore.InvoiceData> query, InvoiceSummaryFilterDto filter)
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
            var searchedNumber = filter.InvoiceNumber.Trim();
            query = query.Where(i => string.Equals(i.InvoiceNumber, searchedNumber, StringComparison.OrdinalIgnoreCase));
        }

        return query;
    }

    private InvoiceSummaryDto MapSummary(InMemoryDataStore.InvoiceData invoiceData)
    {
        var resident = _store.Residents.FirstOrDefault(r => r.ResidentId == invoiceData.ResidentId);
        var user = resident is not null
            ? _store.Users.FirstOrDefault(u => u.UserId == resident.UserId)
            : null;

        var status = _store.InvoiceStatuses.FirstOrDefault(s => s.InvoiceStatusId == invoiceData.InvoiceStatusId);
        var payments = _store.Payments.Where(p => p.InvoiceId == invoiceData.InvoiceId).ToList();

        var totalPaid = Math.Round(payments.Sum(p => p.Amount), 2, MidpointRounding.AwayFromZero);
        var totalAbono = Math.Round(payments.Where(p => p.IsAbono).Sum(p => p.Amount), 2, MidpointRounding.AwayFromZero);
        var rawBalance = Math.Round(invoiceData.TotalAmount - totalPaid, 2, MidpointRounding.AwayFromZero);
        var balance = rawBalance < 0 ? 0 : rawBalance;

        var today = DateOnly.FromDateTime(_dateTimeProvider.UtcNow);
        var daysToDueDate = invoiceData.DueDate.DayNumber - today.DayNumber;

        var isSettled = balance <= 0;
        var isOverdue = !isSettled && invoiceData.DueDate < today;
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
            InvoiceId = invoiceData.InvoiceId,
            ResidentId = invoiceData.ResidentId,
            ResidentName = resident?.FullName ?? string.Empty,
            ResidentEmail = user?.Email ?? string.Empty,
            ApartmentCode = resident?.ApartmentCode ?? string.Empty,
            InvoiceCode = invoiceData.InvoiceCode,
            Prefix = invoiceData.Prefix,
            InvoiceNumber = invoiceData.InvoiceNumber,
            IssueDate = invoiceData.IssueDate,
            DueDate = invoiceData.DueDate,
            CutoffDate = invoiceData.CutoffDate,
            TotalAmount = invoiceData.TotalAmount,
            TotalPaid = totalPaid,
            Balance = balance,
            TotalAbono = totalAbono,
            InvoiceStatusCode = status?.Code ?? string.Empty,
            InvoiceStatusName = status?.Name ?? string.Empty,
            DisplayStatus = displayStatus,
            ColorCode = colorCode,
            IsOverdue = isOverdue,
            IsSettled = isSettled,
            IsDueSoon = isDueSoon,
            DaysToDueDate = daysToDueDate,
            Observation = invoiceData.Observation ?? string.Empty
        };
    }
}
