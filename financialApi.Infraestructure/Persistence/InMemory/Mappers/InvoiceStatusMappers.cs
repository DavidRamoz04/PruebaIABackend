using financialApi.Domain.Entities;

namespace financialApi.Infraestructure.Persistence.InMemory.Mappers;

internal static class InvoiceStatusMappers
{
    public static InMemoryDataStore.InvoiceStatusData ToData(InvoiceStatus status) =>
        new(status.InvoiceStatusId, status.Code, status.Name);

    public static InvoiceStatus ToDomain(InMemoryDataStore.InvoiceStatusData data) =>
        InvoiceStatus.Restore(data.InvoiceStatusId, data.Code, data.Name);
}
