using System;
using System.Security.Cryptography;
using System.Text;
using financialApi.Application.Services;

namespace financialApi.Infraestructure.Services;

public class PasswordHasher : IPasswordHasher
{
    public string HashPassword(string plainText)
    {
        if (string.IsNullOrWhiteSpace(plainText))
        {
            throw new ArgumentException("La contraseña no puede estar vacía.", nameof(plainText));
        }

        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(plainText);
        var hashBytes = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hashBytes);
    }

    public bool VerifyHashedPassword(string hashedPassword, string plainText)
    {
        if (hashedPassword is null)
        {
            return false;
        }

        var computedHash = HashPassword(plainText);
        return string.Equals(hashedPassword, computedHash, StringComparison.Ordinal);
    }
}
