using System;
using financialApi.Application.Services;

namespace financialApi.Infraestructure.Services;

public class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
