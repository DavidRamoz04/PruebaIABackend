using financialApi.Domain.Entities;

namespace financialApi.Infraestructure.Persistence.InMemory.Mappers;

internal static class PaymentMappers
{
    public static InMemoryDataStore.PaymentData ToData(Payment payment) =>
        new(payment.PaymentId,
            payment.InvoiceId,
            payment.PaymentDate,
            payment.Amount,
            payment.IsAbono,
            payment.PaymentMethodId,
            payment.Reference,
            payment.CreatedByUserId,
            payment.CreatedAt);

    public static Payment ToDomain(InMemoryDataStore.PaymentData data) =>
        Payment.Restore(data.PaymentId,
            data.InvoiceId,
            data.PaymentDate,
            data.Amount,
            data.IsAbono,
            data.PaymentMethodId,
            data.Reference,
            data.CreatedByUserId,
            data.CreatedAt);
}
