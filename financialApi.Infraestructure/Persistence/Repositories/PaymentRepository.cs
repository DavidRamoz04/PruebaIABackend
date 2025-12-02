using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Repositories;
using financialApi.Domain.Entities;
using financialApi.Infraestructure.Persistence.Context;
using financialApi.Infraestructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace financialApi.Infraestructure.Persistence.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly DataBaseContext _context;

    public PaymentRepository(DataBaseContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Payment payment, CancellationToken cancellationToken = default)
    {
        var data = ToData(payment);
        await _context.Payments.AddAsync(data, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<decimal> GetTotalPaidAsync(Guid invoiceId, CancellationToken cancellationToken = default)
    {
        var total = await _context.Payments
            .Where(p => p.InvoiceId == invoiceId)
            .SumAsync(p => (decimal?)p.Amount, cancellationToken);

        return total ?? 0m;
    }

    private static PaymentData ToData(Payment payment)
        => new()
        {
            PaymentId = payment.PaymentId,
            InvoiceId = payment.InvoiceId,
            PaymentDate = payment.PaymentDate,
            Amount = payment.Amount,
            IsAbono = payment.IsAbono,
            PaymentMethodId = payment.PaymentMethodId,
            Reference = payment.Reference,
            CreatedByUserId = payment.CreatedByUserId,
            CreatedAt = payment.CreatedAt
        };
}
