using Application.Abstractions;
using Application.Dtos.Requests;
using Application.Exceptions;
using Domain.Entities;

namespace Application.Services;

public class AuthService(IGenericRepository<AdminUser, Guid> admins, IUnitOfWork unitOfWork, IPasswordHasherService hasher)
{
    public async Task<AdminUser> ValidateCredentials(LoginRequest r, CancellationToken ct)
    {
        var email = Normalize(r.Email);
        var user = await admins.FirstOrDefault(x => x.Email == email, ct);
        // Same error for unknown email and wrong password, so emails can't be probed.
        if (user is null || !hasher.Verify(user.PasswordHash, r.Password)) throw new NotAuthorizedException("INVALID_CREDENTIALS");
        return user;
    }

    public async Task<AdminUser> Get(Guid id) =>
        await admins.GetById(id) ?? throw new NotAuthorizedException("ADMIN_NOT_FOUND");

    public async Task<AdminUser> ChangeAccount(Guid id, ChangeAccountRequest r, CancellationToken ct)
    {
        var user = await Get(id);
        if (!hasher.Verify(user.PasswordHash, r.CurrentPassword)) throw new BadRequestException("CURRENT_PASSWORD_WRONG");
        if (!string.IsNullOrWhiteSpace(r.NewEmail))
        {
            var email = Normalize(r.NewEmail);
            if (await admins.Any(x => x.Email == email && x.Id != id, ct)) throw new ConflictException("EMAIL_TAKEN");
            user.Email = email;
        }
        if (!string.IsNullOrEmpty(r.NewPassword)) user.PasswordHash = hasher.Hash(r.NewPassword);
        user.UpdatedAtUtc = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
        return user;
    }

    public static string Normalize(string email) => email.Trim().ToLowerInvariant();
}
