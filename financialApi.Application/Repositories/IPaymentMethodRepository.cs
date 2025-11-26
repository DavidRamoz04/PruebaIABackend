using System.Threading;
using System.Threading.Tasks;
using financialApi.Domain.Entities;

namespace financialApi.Application.Repositories;

public interface IPaymentMethodRepository
{
    Task<PaymentMethod?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
}
