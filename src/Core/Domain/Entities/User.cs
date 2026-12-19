using Domain.Abstractions;

namespace Domain.Entities;

/// <summary>A site reader (blog comments, reactions). Separate from <see cref="AdminUser"/>.</summary>
public class User : Entity
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;          // stored normalized (trimmed, lower-case)
    public string DisplayName { get; set; } = string.Empty;
    public string? PasswordHash { get; set; }                  // null for social-only accounts
    public bool EmailConfirmed { get; set; }
    /// <summary>Rotated on password change; embedded in reset tokens so a used token stops working.</summary>
    public string SecurityStamp { get; set; } = Guid.NewGuid().ToString("N");
    public string? GoogleId { get; set; }
    public string? FacebookId { get; set; }
    public string? AvatarUrl { get; set; }
}
