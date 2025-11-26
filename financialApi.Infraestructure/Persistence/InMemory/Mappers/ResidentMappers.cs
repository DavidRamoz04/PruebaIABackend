using financialApi.Domain.Entities;
using financialApi.Domain.ValueObjects;

namespace financialApi.Infraestructure.Persistence.InMemory.Mappers;

internal static class ResidentMappers
{
    public static InMemoryDataStore.ResidentData ToData(Resident resident) =>
        new(resident.ResidentId, resident.UserId, resident.FullName, resident.DocumentNumber, resident.ApartmentCode.Value, resident.Phone, resident.IsActive);

    public static Resident ToDomain(InMemoryDataStore.ResidentData data) =>
        Resident.Restore(data.ResidentId, data.UserId, data.FullName, data.DocumentNumber, ApartmentCode.FromExisting(data.ApartmentCode), data.Phone, data.IsActive);
}
