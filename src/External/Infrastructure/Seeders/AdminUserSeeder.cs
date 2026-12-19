using Application.Abstractions;
using Application.Services;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Infrastructure.Seeders;

/// <summary>Creates the first admin from AdminSeed:Email / AdminSeed:Password when no admin exists.</summary>
public class AdminUserSeeder(AppDbContext db, IOptions<AdminSeedOptions> options, IPasswordHasherService hasher) : ISeeder
{
    public int Order => 0;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await db.AdminUsers.AnyAsync(cancellationToken)) return;

        var seed = options.Value;
        if (string.IsNullOrWhiteSpace(seed.Email) || string.IsNullOrWhiteSpace(seed.Password))
            throw new InvalidOperationException("AdminSeed:Email and AdminSeed:Password must be set to create the first admin.");

        var now = DateTime.UtcNow;
        var admin = new AdminUser { Id = Guid.NewGuid(), Email = AuthService.Normalize(seed.Email), CreatedAtUtc = now, UpdatedAtUtc = now };
        admin.PasswordHash = hasher.Hash(admin, seed.Password);
        db.AdminUsers.Add(admin);
        await db.SaveChangesAsync(cancellationToken);
    }
}
