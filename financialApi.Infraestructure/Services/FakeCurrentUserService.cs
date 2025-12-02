using System;
using financialApi.Application.Services;

namespace financialApi.Infraestructure.Services;

public class FakeCurrentUserService : ICurrentUserService
{
    private static readonly Guid DefaultUserId = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000100");

    public Guid? GetCurrentUserId() => DefaultUserId;
}
