using System;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Domain.Entities;

namespace financialApi.Application.Repositories;

public interface IPaymentRepository
{
    Task AddAsync(Payment payment, CancellationToken cancellationToken = default);
    Task<decimal> GetTotalPaidAsync(Guid invoiceId, CancellationToken cancellationToken = default);
}
