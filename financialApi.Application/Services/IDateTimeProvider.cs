using System;

namespace financialApi.Application.Services;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
