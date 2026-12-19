using Application.Abstractions;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services;

public class PasswordHasherService : IPasswordHasherService
{
    // The default hasher ignores the user argument, so one instance serves admins and readers.
    private readonly PasswordHasher<object> hasher = new();
    private static readonly object NoUser = new();

    public string Hash(string password) => hasher.HashPassword(NoUser, password);

    public bool Verify(string? hash, string password) =>
        !string.IsNullOrEmpty(hash) && hasher.VerifyHashedPassword(NoUser, hash, password) != PasswordVerificationResult.Failed;
}
