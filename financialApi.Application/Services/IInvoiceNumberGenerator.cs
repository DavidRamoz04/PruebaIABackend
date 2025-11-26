namespace financialApi.Application.Services;

public interface IInvoiceNumberGenerator
{
    string GeneratePrefix();
    string GenerateInvoiceNumber();
}
