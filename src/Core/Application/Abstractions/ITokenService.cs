namespace Application.Abstractions;

/// <summary>Signed, expiring, URL-safe tokens for email links (confirm email, reset password).</summary>
public interface ITokenService
{
    string Create(string purpose, string payload, TimeSpan lifetime);
    /// <summary>Returns the payload, or null when the token is forged, expired or for another purpose.</summary>
    string? Read(string purpose, string token);
}
