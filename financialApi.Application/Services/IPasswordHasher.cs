namespace financialApi.Application.Services;

public interface IPasswordHasher
{
    string HashPassword(string plainText);
    bool VerifyHashedPassword(string hashedPassword, string plainText);
}
