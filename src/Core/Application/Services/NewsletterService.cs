using System.Security.Cryptography;
using Application.Abstractions;
using Application.Exceptions;
using Application.Options;
using Domain.Entities;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace Application.Services;

public class NewsletterService(
    IGenericRepository<Subscriber, Guid> subscribers,
    IUnitOfWork unitOfWork,
    IEmailService email,
    IOptions<AppOptions> app)
{
    private string Url => app.Value.PublicUrl.TrimEnd('/');

    /// <summary>Public sign-up: creates an unconfirmed subscriber and emails a confirmation link (double opt-in).</summary>
    public async Task Subscribe(string address, CancellationToken ct)
    {
        var normalized = AuthService.Normalize(address);
        var sub = await subscribers.FirstOrDefault(s => s.Email == normalized, ct);
        if (sub is { Confirmed: true }) return; // already subscribed; same response so emails can't be probed
        if (sub is null)
        {
            sub = new Subscriber { Id = Guid.NewGuid(), Email = normalized, Token = NewToken(), CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow };
            subscribers.Add(sub);
            await unitOfWork.SaveChangesAsync(ct);
        }
        await email.SendAsync(sub.Email, "Confirm your subscription",
            $"Please confirm you want to receive new posts by email:\n{Url}/newsletter/confirm?token={sub.Token}\n\nIf you didn't ask for this, ignore this email.", ct);
    }

    public async Task Confirm(string token, CancellationToken ct)
    {
        var sub = await subscribers.FirstOrDefault(s => s.Token == token, ct) ?? throw new BadRequestException("INVALID_TOKEN");
        sub.Confirmed = true;
        sub.UpdatedAtUtc = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task Unsubscribe(string token, CancellationToken ct)
    {
        var sub = await subscribers.FirstOrDefault(s => s.Token == token, ct);
        if (sub is null) return; // already gone
        subscribers.Remove(sub);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public Task<bool> IsSubscribed(string address, CancellationToken ct) =>
        subscribers.Any(s => s.Email == address && s.Confirmed, ct);

    /// <summary>One-click toggle for signed-in readers whose email is already verified.</summary>
    public async Task SetForVerifiedEmail(string address, bool subscribed, CancellationToken ct)
    {
        var sub = await subscribers.FirstOrDefault(s => s.Email == address, ct);
        if (subscribed)
        {
            if (sub is null)
                subscribers.Add(new Subscriber { Id = Guid.NewGuid(), Email = address, Token = NewToken(), Confirmed = true, CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow });
            else
                sub.Confirmed = true;
        }
        else if (sub is not null)
        {
            subscribers.Remove(sub);
        }
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task NotifyNewPost(BlogPost post, CancellationToken ct)
    {
        // shortcut: sends sequentially inside the publish request; move to a background queue once a real email provider is wired in.
        foreach (var sub in await subscribers.List(s => s.Confirmed, ct))
        {
            await email.SendAsync(sub.Email, $"New post: {post.Title}",
                $"{post.Title}\n{post.Subtitle}\n\nRead it here: {Url}/blog/{post.Slug}\n\n" +
                $"Unsubscribe: {Url}/newsletter/unsubscribe?token={sub.Token}", ct);
        }
    }

    private static string NewToken() => WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
}
