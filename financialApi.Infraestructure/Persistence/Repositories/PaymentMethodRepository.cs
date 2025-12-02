using System;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Repositories;
using financialApi.Domain.Entities;
using financialApi.Infraestructure.Persistence.Context;
using financialApi.Infraestructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace financialApi.Infraestructure.Persistence.Repositories;

public class PaymentMethodRepository : IPaymentMethodRepository
{
    private readonly DataBaseContext _context;

    public PaymentMethodRepository(DataBaseContext context)
    {
        _context = context;
    }

    public async Task<PaymentMethod?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return null;
        }

        var normalized = code.Trim().ToUpperInvariant();

        var method = await _context.PaymentMethods
            .AsNoTracking()
            .FirstOrDefaultAsync(pm => pm.Code.ToUpper() == normalized, cancellationToken);

        return method is null ? null : ToDomain(method);
    }

    private static PaymentMethod ToDomain(PaymentMethodData data)
        => PaymentMethod.Restore(data.PaymentMethodId, data.Code, data.Name, data.Description ?? string.Empty);
}
