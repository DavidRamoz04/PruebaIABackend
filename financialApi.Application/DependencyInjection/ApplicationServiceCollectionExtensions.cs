using financialApi.Application.UseCases.Invoices;
using financialApi.Application.UseCases.Payments;
using financialApi.Application.UseCases.Residents;
using financialApi.Application.UseCases.Users;
using Microsoft.Extensions.DependencyInjection;

namespace financialApi.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateInvoiceUseCase, CreateInvoiceUseCase>();
        services.AddScoped<IGetResidentInvoiceSummariesUseCase, GetResidentInvoiceSummariesUseCase>();
        services.AddScoped<IGetAdminInvoiceSummariesUseCase, GetAdminInvoiceSummariesUseCase>();
        services.AddScoped<IGetInvoiceDetailUseCase, GetInvoiceDetailUseCase>();
        services.AddScoped<IRegisterResidentUseCase, RegisterResidentUseCase>();
        services.AddScoped<IGetResidentInvoiceHistoryUseCase, GetResidentInvoiceHistoryUseCase>();
        services.AddScoped<IRegisterUserUseCase, RegisterUserUseCase>();
        services.AddScoped<ILoginUseCase, LoginUseCase>();
        services.AddScoped<IGetAllUsersUseCase, GetAllUsersUseCase>();
        services.AddScoped<IRegisterPaymentUseCase, RegisterPaymentUseCase>();

        return services;
    }
}
