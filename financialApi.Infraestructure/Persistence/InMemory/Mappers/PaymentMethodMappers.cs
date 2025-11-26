using financialApi.Domain.Entities;

namespace financialApi.Infraestructure.Persistence.InMemory.Mappers;

internal static class PaymentMethodMappers
{
    public static InMemoryDataStore.PaymentMethodData ToData(PaymentMethod method) =>
        new(method.PaymentMethodId,
            method.Code,
            method.Name,
            method.Description);

    public static PaymentMethod ToDomain(InMemoryDataStore.PaymentMethodData data) =>
        PaymentMethod.Restore(data.PaymentMethodId, data.Code, data.Name, data.Description);
}
