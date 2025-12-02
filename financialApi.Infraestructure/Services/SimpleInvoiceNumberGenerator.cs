using System;
using System.Globalization;
using financialApi.Application.Services;

namespace financialApi.Infraestructure.Services;

public class SimpleInvoiceNumberGenerator : IInvoiceNumberGenerator
{
    private static readonly object _sync = new();
    private static int _sequence = 0;

    public string GeneratePrefix()
    {
        return DateTime.UtcNow.ToString("yyyyMM", CultureInfo.InvariantCulture);
    }

    public string GenerateInvoiceNumber()
    {
        lock (_sync)
        {
            _sequence = (_sequence + 1) % 1000000;
            return _sequence.ToString("D6", CultureInfo.InvariantCulture);
        }
    }
}
