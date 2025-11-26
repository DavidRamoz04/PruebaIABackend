using financialApi.Domain.Entities;

namespace financialApi.Infraestructure.Persistence.InMemory.Mappers;

internal static class ChargeTypeMappers
{
    public static InMemoryDataStore.ChargeTypeData ToData(ChargeType chargeType) =>
        new(chargeType.ChargeTypeId,
            chargeType.Code,
            chargeType.Name,
            chargeType.Description);

    public static ChargeType ToDomain(InMemoryDataStore.ChargeTypeData data) =>
        ChargeType.Restore(data.ChargeTypeId, data.Code, data.Name, data.Description);
}
