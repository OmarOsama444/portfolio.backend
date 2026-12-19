using System.Security.Cryptography;
using Application.Abstractions;
using Microsoft.AspNetCore.DataProtection;

namespace Infrastructure.Services;

public class DataProtectionTokenService(IDataProtectionProvider provider) : ITokenService
{
    private ITimeLimitedDataProtector For(string purpose) =>
        provider.CreateProtector("Portfolio.Tokens", purpose).ToTimeLimitedDataProtector();

    public string Create(string purpose, string payload, TimeSpan lifetime) => For(purpose).Protect(payload, lifetime);

    public string? Read(string purpose, string token)
    {
        try
        {
            return For(purpose).Unprotect(token);
        }
        catch (CryptographicException)
        {
            return null; // tampered, expired, or created for another purpose
        }
    }
}
