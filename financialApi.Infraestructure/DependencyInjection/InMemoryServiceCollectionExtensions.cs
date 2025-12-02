using System;
using financialApi.Application.Repositories;
using financialApi.Application.Services;
using financialApi.Application.UseCases.Residents;
using financialApi.Infraestructure.Persistence.Context;
using financialApi.Infraestructure.Persistence.Repositories;
using financialApi.Infraestructure.Queries;
using financialApi.Infraestructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace financialApi.Infraestructure.DependencyInjection;

public static class FinancialInfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddPostgreSqlFinancialInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
        }

        services.AddDbContext<DataBaseContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IResidentRepository, ResidentRepository>();
        services.AddScoped<IResidentQueries, ResidentQueries>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<IInvoiceReadRepository, InvoiceReadRepository>();
        services.AddScoped<IInvoiceStatusRepository, InvoiceStatusRepository>();
        services.AddScoped<IChargeTypeRepository, ChargeTypeRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IPaymentMethodRepository, PaymentMethodRepository>();

        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddSingleton<IInvoiceNumberGenerator, SimpleInvoiceNumberGenerator>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ICurrentUserService, FakeCurrentUserService>();

        return services;
    }
}
