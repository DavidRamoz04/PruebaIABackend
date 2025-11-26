using System;

namespace financialApi.Application.Services;

public interface ICurrentUserService
{
    Guid? GetCurrentUserId();
}
