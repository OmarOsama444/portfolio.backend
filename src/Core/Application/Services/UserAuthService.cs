using Application.Abstractions;
using Application.Dtos.Requests;
using Application.Dtos.Responses;
using Application.Exceptions;
using Application.Options;
using Domain.Entities;
using Microsoft.Extensions.Options;

namespace Application.Services;

public class UserAuthService(
    IGenericRepository<User, Guid> users,
    IUnitOfWork unitOfWork,
    IPasswordHasherService hasher,
    ITokenService tokens,
    IEmailService email,
    NewsletterService newsletter,
    IOptions<AppOptions> app)
{
    private const string ConfirmPurpose = "confirm-email";
    private const string ResetPurpose = "reset-password";
    private string Url => app.Value.PublicUrl.TrimEnd('/');

    public async Task<User> Register(RegisterRequest r, CancellationToken ct)
    {
        var address = AuthService.Normalize(r.Email);
        if (await users.Any(u => u.Email == address, ct)) throw new ConflictException("EMAIL_TAKEN");
        var user = new User
        {
            Id = Guid.NewGuid(), Email = address, DisplayName = r.DisplayName.Trim(), PasswordHash = hasher.Hash(r.Password),
            CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow,
        };
        users.Add(user);
        await unitOfWork.SaveChangesAsync(ct);
        await SendConfirmation(user, ct);
        return user;
    }

    public async Task<User> Login(LoginRequest r, CancellationToken ct)
    {
        var address = AuthService.Normalize(r.Email);
        var user = await users.FirstOrDefault(u => u.Email == address, ct);
        if (user is null || !hasher.Verify(user.PasswordHash, r.Password)) throw new NotAuthorizedException("INVALID_CREDENTIALS");
        return user;
    }

    public async Task<User> Get(Guid id) => await users.GetById(id) ?? throw new NotAuthorizedException("USER_NOT_FOUND");

    public async Task<UserResponse> ToResponse(User u, CancellationToken ct) =>
        new(u.Id, u.Email, u.DisplayName, u.EmailConfirmed, u.PasswordHash is not null, u.AvatarUrl, await newsletter.IsSubscribed(u.Email, ct));

    public async Task SendConfirmation(User user, CancellationToken ct)
    {
        if (user.EmailConfirmed) return;
        var token = tokens.Create(ConfirmPurpose, $"{user.Id}|{user.Email}", TimeSpan.FromDays(2));
        await email.SendAsync(user.Email, "Confirm your email",
            $"Hi {user.DisplayName},\n\nConfirm your email to start commenting:\n{Url}/confirm-email?token={token}\n\nThis link expires in 2 days.", ct);
    }

    public async Task ConfirmEmail(string token, CancellationToken ct)
    {
        var parts = tokens.Read(ConfirmPurpose, token)?.Split('|');
        if (parts is not [var id, var address] || !Guid.TryParse(id, out var userId)) throw new BadRequestException("INVALID_TOKEN");
        var user = await users.GetById(userId);
        if (user is null || user.Email != address) throw new BadRequestException("INVALID_TOKEN");
        user.EmailConfirmed = true;
        user.UpdatedAtUtc = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
    }

    /// <summary>Always succeeds from the caller's view, so it can't be used to find out which emails have accounts.</summary>
    public async Task ForgotPassword(string address, CancellationToken ct)
    {
        var normalized = AuthService.Normalize(address);
        var user = await users.FirstOrDefault(u => u.Email == normalized, ct);
        if (user is null) return;
        var token = tokens.Create(ResetPurpose, $"{user.Id}|{user.SecurityStamp}", TimeSpan.FromHours(1));
        await email.SendAsync(user.Email, "Reset your password",
            $"Hi {user.DisplayName},\n\nReset your password here:\n{Url}/reset-password?token={token}\n\nThis link expires in 1 hour. If you didn't ask for it, ignore this email.", ct);
    }

    public async Task<User> ResetPassword(ResetPasswordRequest r, CancellationToken ct)
    {
        var parts = tokens.Read(ResetPurpose, r.Token)?.Split('|');
        if (parts is not [var id, var stamp] || !Guid.TryParse(id, out var userId)) throw new BadRequestException("INVALID_TOKEN");
        var user = await users.GetById(userId);
        if (user is null || user.SecurityStamp != stamp) throw new BadRequestException("INVALID_TOKEN"); // stamp changes after use
        SetPassword(user, r.NewPassword);
        user.EmailConfirmed = true; // they just proved they own the inbox
        await unitOfWork.SaveChangesAsync(ct);
        return user;
    }

    public async Task<User> UpdateProfile(Guid id, UpdateMeRequest r, CancellationToken ct)
    {
        var user = await Get(id);
        user.DisplayName = r.DisplayName.Trim();
        user.UpdatedAtUtc = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
        return user;
    }

    /// <summary>Changes the password; social-only accounts (no password yet) may set one without a current password.</summary>
    public async Task ChangePassword(Guid id, ChangePasswordRequest r, CancellationToken ct)
    {
        var user = await Get(id);
        if (user.PasswordHash is not null && !hasher.Verify(user.PasswordHash, r.CurrentPassword ?? ""))
            throw new BadRequestException("CURRENT_PASSWORD_WRONG");
        SetPassword(user, r.NewPassword);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetNewsletter(Guid id, bool subscribed, CancellationToken ct)
    {
        var user = await Get(id);
        if (subscribed && !user.EmailConfirmed) throw new ForbiddenException("EMAIL_NOT_CONFIRMED");
        await newsletter.SetForVerifiedEmail(user.Email, subscribed, ct);
    }

    /// <summary>
    /// Finds or creates the reader for a Google/Facebook sign-in. An existing account with the same email is linked,
    /// because both providers only return verified emails.
    /// </summary>
    public async Task<User> ExternalLogin(string provider, string providerKey, string? address, string? name, string? avatar, CancellationToken ct)
    {
        var isGoogle = provider == "Google";
        var user = isGoogle
            ? await users.FirstOrDefault(u => u.GoogleId == providerKey, ct)
            : await users.FirstOrDefault(u => u.FacebookId == providerKey, ct);

        if (user is null)
        {
            if (string.IsNullOrWhiteSpace(address)) throw new BadRequestException("EXTERNAL_EMAIL_REQUIRED");
            var normalized = AuthService.Normalize(address);
            user = await users.FirstOrDefault(u => u.Email == normalized, ct);
            if (user is null)
            {
                user = new User
                {
                    Id = Guid.NewGuid(), Email = normalized, DisplayName = string.IsNullOrWhiteSpace(name) ? normalized.Split('@')[0] : name.Trim(),
                    CreatedAtUtc = DateTime.UtcNow,
                };
                users.Add(user);
            }
            if (isGoogle) user.GoogleId = providerKey; else user.FacebookId = providerKey;
        }

        user.EmailConfirmed = true;
        user.AvatarUrl ??= avatar;
        user.UpdatedAtUtc = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
        return user;
    }

    private void SetPassword(User user, string password)
    {
        user.PasswordHash = hasher.Hash(password);
        user.SecurityStamp = Guid.NewGuid().ToString("N");
        user.UpdatedAtUtc = DateTime.UtcNow;
    }
}
